using System.Net.Mail;
using System.Security.Cryptography;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Sales;

/// <inheritdoc cref="IOrderService"/>
public class OrderService(
    IOrderRepository orders,
    IOrderStatusHistoryRepository history,
    ICartService cartService,
    IPaymentService paymentService,
    IOtpService otpService,
    IOrderNotificationService orderNotifications,
    IOrderAccessService orderAccess,
    IAccountService accountService,
    ICurrentUserService currentUser,
    IOptionsMonitor<PaymentSettings> paymentOptions,
    IOptionsMonitor<CheckoutSettings> checkoutOptions,
    IMapper mapper,
    TimeProvider clock,
    ILogger<OrderService> logger) : IOrderService
{
    private const int AdminPageSize = 20;

    public async Task<CheckoutSummaryDto> GetCheckoutSummaryAsync(CancellationToken ct = default) => new()
    {
        Cart = await cartService.GetCartAsync(ct),
        PaymentMethods = paymentService.GetAvailableMethods(),
        FullName = currentUser.IsAuthenticated ? currentUser.FullName : null,
        Email = currentUser.IsAuthenticated ? currentUser.Email : null
    };

    public async Task<ServiceResult<PlacedOrderDto>> PlaceOrderAsync(PlaceOrderDto dto, CancellationToken ct = default)
    {
        var errors = Validate(dto);
        if (errors.Count > 0) return ServiceResult<PlacedOrderDto>.Failure(errors.ToArray());
        dto.Phone = PhoneNumberHelper.NormalizePakistaniMobile(dto.Phone)!;

        var method = paymentService.GetAvailableMethods().FirstOrDefault(m => m.Method == dto.PaymentMethod);
        if (method is null) return ServiceResult<PlacedOrderDto>.Failure("Please choose a payment method.");

        var cart = await cartService.GetCartAsync(ct);
        if (cart.IsEmpty) return ServiceResult<PlacedOrderDto>.Failure("Your cart is empty.");
        if (!cart.CanCheckout) return ServiceResult<PlacedOrderDto>.Failure(cart.Warnings.FirstOrDefault() ?? "Please check your cart.");
        if (cart.DiscountMessage is not null) return ServiceResult<PlacedOrderDto>.Failure(cart.DiscountMessage);

        var order = mapper.Map<Order>(dto);
        order.OrderNumber = await NewOrderNumberAsync(ct);
        order.UserId = currentUser.IsAuthenticated ? currentUser.UserId : null;
        order.Subtotal = cart.Subtotal;
        order.DiscountTotal = cart.DiscountTotal;
        order.DiscountCodeText = cart.DiscountTotal > 0 ? cart.DiscountCode : null;
        order.DiscountCodeId = cart.DiscountTotal > 0 ? cart.DiscountCodeId : null;
        order.ShippingFee = cart.ShippingFee;
        order.GrandTotal = cart.GrandTotal;
        order.PlacedAt = clock.GetUtcNow().UtcDateTime;
        order.Status = OrderStatus.Pending;
        order.PaymentStatus = dto.PaymentMethod == PaymentMethod.CashOnDelivery ? PaymentStatus.Unpaid : PaymentStatus.Pending;
        order.Items = mapper.Map<List<OrderItem>>(cart.Lines.Where(l => l.IsAvailable));
        order.StatusHistory.Add(new OrderStatusHistory
        {
            Status = OrderStatus.Pending,
            Note = dto.PaymentMethod == PaymentMethod.CashOnDelivery ? "Order created, waiting for the text-message code." : $"Order created, waiting for {method.DisplayName} payment."
        });

        var stockError = await orders.PlaceAsync(order, cart.CartId, ct);
        if (stockError is not null) return ServiceResult<PlacedOrderDto>.Failure(stockError);

        orderAccess.Grant(order.OrderNumber);
        logger.LogInformation("Order {OrderNumber} created ({Method}, {Total})", order.OrderNumber, order.PaymentMethod, order.GrandTotal);

        var requiresOtp = dto.PaymentMethod == PaymentMethod.CashOnDelivery && paymentOptions.CurrentValue.CashOnDelivery.RequireOtp;
        if (dto.PaymentMethod == PaymentMethod.CashOnDelivery && !requiresOtp)
            await MarkPlacedAsync(order.Id, "Cash on delivery order placed.", o => { }, ct);

        return ServiceResult<PlacedOrderDto>.Success(new PlacedOrderDto
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            PaymentMethod = order.PaymentMethod,
            GrandTotal = order.GrandTotal,
            RequiresOtp = requiresOtp,
            RequiresRedirect = method.RequiresRedirect
        });
    }

    // ---------- Cash on delivery ----------

    public async Task<OtpSendResultDto> SendCodOtpAsync(string orderNumber, CancellationToken ct = default)
    {
        var order = await GetOwnOrderAsync(orderNumber, ct);
        if (order is null) return new OtpSendResultDto { Error = "We couldn't find that order." };
        if (!mapper.Map<OrderDetailDto>(order).AwaitingVerification) return new OtpSendResultDto { Error = "This order is already confirmed." };

        return await otpService.SendAsync(order.Phone, OtpPurpose.CodOrderVerification, order.OrderNumber, ct);
    }

    public async Task<ServiceResult> VerifyCodOtpAsync(string orderNumber, string code, CancellationToken ct = default)
    {
        var order = await GetOwnOrderAsync(orderNumber, ct);
        if (order is null) return ServiceResult.Failure("We couldn't find that order.");
        if (!mapper.Map<OrderDetailDto>(order).AwaitingVerification) return ServiceResult.Success();

        var check = await otpService.VerifyAsync(order.Phone, OtpPurpose.CodOrderVerification, order.OrderNumber, code, ct);
        if (!check.Succeeded) return check;

        await MarkPlacedAsync(order.Id, "Phone confirmed by text-message code. Cash on delivery.", o => o.IsPhoneVerified = true, ct);
        return ServiceResult.Success();
    }

    // ---------- Online payment ----------

    public async Task<ServiceResult<PlacedOrderDto>> ChangePaymentMethodAsync(string orderNumber, PaymentMethod method, CancellationToken ct = default)
    {
        var order = await GetOwnOrderAsync(orderNumber, ct);
        if (order is null) return ServiceResult<PlacedOrderDto>.Failure("We couldn't find that order.");

        var detail = mapper.Map<OrderDetailDto>(order);
        if (!detail.AwaitingPayment && !detail.AwaitingVerification)
            return ServiceResult<PlacedOrderDto>.Failure("This order is already confirmed.");

        var option = paymentService.GetAvailableMethods().FirstOrDefault(m => m.Method == method);
        if (option is null) return ServiceResult<PlacedOrderDto>.Failure("That payment method is not available.");

        await orders.PatchAsync(order.Id, o =>
        {
            o.PaymentMethod = method;
            o.PaymentStatus = method == PaymentMethod.CashOnDelivery ? PaymentStatus.Unpaid : PaymentStatus.Pending;
        }, ct);

        var requiresOtp = method == PaymentMethod.CashOnDelivery && paymentOptions.CurrentValue.CashOnDelivery.RequireOtp;
        if (method == PaymentMethod.CashOnDelivery && !requiresOtp)
            await MarkPlacedAsync(order.Id, "Switched to cash on delivery.", o => { }, ct);

        return ServiceResult<PlacedOrderDto>.Success(new PlacedOrderDto
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            PaymentMethod = method,
            GrandTotal = order.GrandTotal,
            RequiresOtp = requiresOtp,
            RequiresRedirect = option.RequiresRedirect
        });
    }

    public async Task<ServiceResult<PaymentInitiationResultDto>> StartPaymentAsync(string orderNumber, CancellationToken ct = default)
    {
        var order = await GetOwnOrderAsync(orderNumber, ct);
        if (order is null) return ServiceResult<PaymentInitiationResultDto>.Failure("We couldn't find that order.");
        if (!mapper.Map<OrderDetailDto>(order).AwaitingPayment)
            return ServiceResult<PaymentInitiationResultDto>.Failure("This order doesn't need an online payment.");

        var result = await paymentService.InitiateAsync(mapper.Map<PaymentRequestDto>(order), ct);
        return result.Succeeded
            ? ServiceResult<PaymentInitiationResultDto>.Success(result)
            : ServiceResult<PaymentInitiationResultDto>.Failure(result.Message ?? "The payment could not be started.");
    }

    public async Task<PaymentReturnResultDto> HandlePaymentReturnAsync(
        PaymentMethod method, IReadOnlyDictionary<string, string> fields, CancellationToken ct = default)
    {
        var continuation = await paymentService.ContinueAsync(method, fields, ct);
        if (continuation is not null) return new PaymentReturnResultDto { PaymentStatus = PaymentStatus.Pending, Continuation = continuation };

        var callback = await paymentService.HandleCallbackAsync(method, fields, ct);
        var order = callback.OrderId is int id ? await orders.GetByIdAsync(id, ct: ct) : null;
        if (order is null)
            return new PaymentReturnResultDto { PaymentStatus = PaymentStatus.Failed, Message = "We couldn't match this payment to an order." };

        // Coming back from the provider proves this browser started the payment.
        orderAccess.Grant(order.OrderNumber);
        var result = new PaymentReturnResultDto { OrderNumber = order.OrderNumber, PaymentStatus = callback.Status };
        var name = method == PaymentMethod.JazzCash ? "JazzCash" : method == PaymentMethod.Easypaisa ? "Easypaisa" : method.ToString();

        if (order.PaymentStatus == PaymentStatus.Paid)
        {
            result.PaymentStatus = PaymentStatus.Paid;
            result.Message = "Payment received. Thank you!";
            return result;
        }

        // Paid after the order expired and was cancelled automatically: keep the payment on record
        // for the admin to refund or reinstate, but do not revive the order (its stock was released).
        if (callback.Status == PaymentStatus.Paid && order.Status == OrderStatus.Cancelled)
        {
            await orders.PatchAsync(order.Id, o => o.PaymentStatus = PaymentStatus.Paid, ct);
            await history.PostAsync(new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = OrderStatus.Cancelled,
                Note = $"Payment received by {name} (ref {callback.TransactionReference}) after the order had expired. Refund or reinstate it."
            }, ct);
            logger.LogWarning("Order {OrderNumber} paid after it was cancelled", order.OrderNumber);
            result.Message = "We received your payment, but this order had expired. Our team will contact you to arrange your order or a refund.";
            return result;
        }

        switch (callback.Status)
        {
            case PaymentStatus.Paid when order.PaymentMethod == method:
                await MarkPlacedAsync(order.Id, $"Payment received by {name} (ref {callback.TransactionReference}).",
                    o => o.PaymentStatus = PaymentStatus.Paid, ct);
                result.Message = "Payment received. Thank you!";
                break;
            case PaymentStatus.Pending:
                result.Message = $"{name} hasn't confirmed the payment yet. We'll update your order as soon as it does.";
                break;
            default:
                if (callback.IsValidSignature) await orders.PatchAsync(order.Id, o => o.PaymentStatus = PaymentStatus.Failed, ct);
                result.PaymentStatus = PaymentStatus.Failed;
                result.Message = string.IsNullOrWhiteSpace(callback.ResponseMessage)
                    ? "The payment didn't go through. You can try again or pay cash on delivery."
                    : $"The payment didn't go through ({callback.ResponseMessage}). You can try again or pay cash on delivery.";
                break;
        }
        return result;
    }

    // ---------- Customer pages ----------

    public async Task<OrderDetailDto?> GetForCustomerAsync(string orderNumber, CancellationToken ct = default)
    {
        var order = await GetOwnOrderAsync(orderNumber, ct);
        return order is null ? null : mapper.Map<OrderDetailDto>(order);
    }

    public async Task<OrderDetailDto?> TrackAsync(string orderNumber, string phone, CancellationToken ct = default)
    {
        var normalized = PhoneNumberHelper.NormalizePakistaniMobile(phone);
        if (normalized is null || string.IsNullOrWhiteSpace(orderNumber)) return null;

        var order = await orders.GetByNumberWithDetailsAsync(orderNumber.Trim().ToUpperInvariant(), ct);
        if (order is null || (order.Phone != normalized && order.ShippingPhone != normalized)) return null;
        return mapper.Map<OrderDetailDto>(order);
    }

    public async Task<ServiceResult> CreateAccountFromOrderAsync(string orderNumber, string password, CancellationToken ct = default)
    {
        if (currentUser.IsAuthenticated) return ServiceResult.Failure("You're already signed in.");

        var order = await GetOwnOrderAsync(orderNumber, ct);
        if (order is null) return ServiceResult.Failure("We couldn't find that order.");
        if (string.IsNullOrWhiteSpace(order.Email)) return ServiceResult.Failure("This order has no email address, so an account can't be made from it.");

        var registered = await accountService.RegisterCustomerAsync(new RegisterDto
        {
            FullName = order.CustomerName,
            Email = order.Email,
            PhoneNumber = order.Phone,
            Password = password
        }, ct);
        if (!registered.Succeeded) return ServiceResult.Failure(registered.Errors.ToArray());

        // Earlier guest orders with the same email move into the new account too.
        var guestOrders = await orders.GetAllAsync(o => o.UserId == null && o.Email == order.Email, ct: ct);
        foreach (var guestOrder in guestOrders)
            await orders.PatchAsync(guestOrder.Id, o => o.UserId = registered.Data, ct);

        return ServiceResult.Success();
    }

    // ---------- Admin ----------

    public async Task<PagedResultDto<OrderSummaryDto>> GetPageAsync(int page, OrderStatus? status, string? search, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        var (items, total) = await orders.GetPageAsync(page, AdminPageSize, status, search, ct);
        return new PagedResultDto<OrderSummaryDto>
        {
            Items = mapper.Map<List<OrderSummaryDto>>(items),
            Page = page,
            PageSize = AdminPageSize,
            TotalCount = total
        };
    }

    public async Task<PagedResultDto<OrderSummaryDto>> GetPageAsync(OrderAdminQueryDto query, CancellationToken ct = default)
    {
        query.Page = Math.Max(1, query.Page);
        var (items, total) = await orders.GetAdminPageAsync(query, AdminPageSize, ct);
        return new PagedResultDto<OrderSummaryDto>
        {
            Items = mapper.Map<List<OrderSummaryDto>>(items),
            Page = query.Page,
            PageSize = AdminPageSize,
            TotalCount = total
        };
    }

    public async Task<ServiceResult> MarkPaidAsync(int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct: ct);
        if (order is null) return ServiceResult.Failure("Order not found.");
        if (order.PaymentMethod != PaymentMethod.CashOnDelivery) return ServiceResult.Failure("Only cash on delivery orders are marked paid by hand. Online payments update themselves.");
        if (order.PaymentStatus == PaymentStatus.Paid) return ServiceResult.Failure("This order is already paid.");
        if (order.Status is OrderStatus.Cancelled or OrderStatus.Returned) return ServiceResult.Failure("This order is closed.");
        if (order.Status == OrderStatus.Pending && !order.IsPhoneVerified) return ServiceResult.Failure("The customer hasn't confirmed this order with the text-message code yet.");

        await orders.PatchAsync(order.Id, o => o.PaymentStatus = PaymentStatus.Paid, ct);
        await history.PostAsync(new OrderStatusHistory
        {
            OrderId = order.Id,
            Status = order.Status,
            Note = $"Cash received: marked paid by {currentUser.AuditName}.",
            CustomerNotified = false
        }, ct);
        logger.LogInformation("Order {OrderNumber} marked paid (cash on delivery)", order.OrderNumber);
        return ServiceResult.Success();
    }

    public async Task<PagedResultDto<OrderSummaryDto>> GetMyOrdersAsync(int page, int pageSize = 10, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        if (!currentUser.IsAuthenticated || currentUser.UserId is not string userId)
            return new PagedResultDto<OrderSummaryDto> { Page = page, PageSize = pageSize };

        var (items, total) = await orders.GetForUserAsync(userId, page, pageSize, ct);
        return new PagedResultDto<OrderSummaryDto>
        {
            Items = mapper.Map<List<OrderSummaryDto>>(items),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<OrderDetailDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var order = await orders.GetByIdWithDetailsAsync(id, ct);
        return order is null ? null : mapper.Map<OrderDetailDto>(order);
    }

    public async Task<ServiceResult<OrderDetailDto>> UpdateStatusAsync(UpdateOrderStatusDto dto, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(dto.OrderId, ct: ct);
        if (order is null) return ServiceResult<OrderDetailDto>.Failure("Order not found.");
        if (order.Status is OrderStatus.Cancelled or OrderStatus.Returned)
            return ServiceResult<OrderDetailDto>.Failure("This order is closed and can't change any more.");
        if (order.Status == dto.Status && dto.CourierName is null && dto.TrackingNumber is null)
            return ServiceResult<OrderDetailDto>.Failure($"The order is already {dto.Status}.");

        var previous = order.Status;
        await orders.PatchAsync(order.Id, o =>
        {
            o.Status = dto.Status;
            if (!string.IsNullOrWhiteSpace(dto.CourierName)) o.CourierName = dto.CourierName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.TrackingNumber)) o.TrackingNumber = dto.TrackingNumber.Trim();
            if (dto.Status == OrderStatus.Delivered && o.PaymentMethod == PaymentMethod.CashOnDelivery) o.PaymentStatus = PaymentStatus.Paid;
        }, ct);

        if (dto.Status == OrderStatus.Cancelled && previous != OrderStatus.Cancelled)
            await orders.RestockAsync(order.Id, ct);

        OrderNotificationEvent? notification = dto.Status switch
        {
            OrderStatus.Confirmed => OrderNotificationEvent.Confirmed,
            OrderStatus.Shipped => OrderNotificationEvent.Shipped,
            OrderStatus.Delivered => OrderNotificationEvent.Delivered,
            _ => null
        };

        var notified = false;
        var updated = mapper.Map<OrderDetailDto>(await orders.GetByIdWithDetailsAsync(order.Id, ct));
        if (notification is OrderNotificationEvent e && previous != dto.Status)
            notified = await orderNotifications.NotifyAsync(updated, e, ct);

        await history.PostAsync(new OrderStatusHistory
        {
            OrderId = order.Id,
            Status = dto.Status,
            Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(),
            CustomerNotified = notified
        }, ct);

        return ServiceResult<OrderDetailDto>.Success(mapper.Map<OrderDetailDto>(await orders.GetByIdWithDetailsAsync(order.Id, ct)));
    }

    public async Task<int> CancelExpiredUnconfirmedAsync(CancellationToken ct = default)
    {
        var hours = checkoutOptions.CurrentValue.UnconfirmedOrderExpiryHours;
        if (hours <= 0) return 0;

        var cutoff = clock.GetUtcNow().UtcDateTime.AddHours(-hours);
        var expired = await orders.GetUnconfirmedPlacedBeforeAsync(cutoff, ct);
        foreach (var order in expired)
        {
            await orders.PatchAsync(order.Id, o => o.Status = OrderStatus.Cancelled, ct);
            await orders.RestockAsync(order.Id, ct);
            await history.PostAsync(new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = OrderStatus.Cancelled,
                Note = order.PaymentMethod == PaymentMethod.CashOnDelivery
                    ? $"Cancelled automatically: the text-message code was not entered within {hours} hours. Stock returned."
                    : $"Cancelled automatically: payment was not received within {hours} hours. Stock returned."
            }, ct);
            logger.LogInformation("Order {OrderNumber} cancelled automatically (not confirmed in {Hours} h)", order.OrderNumber, hours);
        }
        return expired.Count;
    }

    // ---------- Helpers ----------

    /// <summary>The order when this browser placed it, or it belongs to the signed-in customer.</summary>
    private async Task<Order?> GetOwnOrderAsync(string orderNumber, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(orderNumber)) return null;
        var order = await orders.GetByNumberWithDetailsAsync(orderNumber.Trim().ToUpperInvariant(), ct);
        if (order is null) return null;

        var isOwner = currentUser.IsAuthenticated && order.UserId is not null && order.UserId == currentUser.UserId;
        return isOwner || orderAccess.HasAccess(order.OrderNumber) ? order : null;
    }

    /// <summary>The order now counts as placed: record it and send the "order placed" email and SMS.</summary>
    private async Task MarkPlacedAsync(int orderId, string note, Action<Order> change, CancellationToken ct)
    {
        await orders.PatchAsync(orderId, change, ct);
        var order = mapper.Map<OrderDetailDto>(await orders.GetByIdWithDetailsAsync(orderId, ct));
        var notified = await orderNotifications.NotifyAsync(order, OrderNotificationEvent.Placed, ct);
        await history.PostAsync(new OrderStatusHistory { OrderId = orderId, Status = OrderStatus.Pending, Note = note, CustomerNotified = notified }, ct);
    }

    /// <summary>e.g. BR2611281234: "BR", the date (Pakistan time) and four random digits.</summary>
    private async Task<string> NewOrderNumberAsync(CancellationToken ct)
    {
        var date = clock.GetUtcNow().AddHours(5).ToString("yyMMdd");
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var number = $"BR{date}{RandomNumberGenerator.GetInt32(1000, 10000)}";
            if (!await orders.NumberExistsAsync(number, ct)) return number;
        }
        return $"BR{date}{RandomNumberGenerator.GetInt32(100000, 1000000)}";
    }

    private static List<string> Validate(PlaceOrderDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FullName)) errors.Add("Enter your full name.");
        if (PhoneNumberHelper.NormalizePakistaniMobile(dto.Phone) is null) errors.Add("Enter a Pakistani mobile number, e.g. 0300 1234567.");
        if (!string.IsNullOrWhiteSpace(dto.Email) && !MailAddress.TryCreate(dto.Email.Trim(), out _)) errors.Add("Enter a valid email address, or leave it empty.");
        if (string.IsNullOrWhiteSpace(dto.AddressLine1)) errors.Add("Enter your street address.");
        if (string.IsNullOrWhiteSpace(dto.City)) errors.Add("Enter your city.");
        return errors;
    }
}
