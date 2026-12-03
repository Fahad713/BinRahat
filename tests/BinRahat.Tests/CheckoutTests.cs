using BinRahat.Web.Data;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Interfaces;
using BinRahat.Web.Services.Payments;
using BinRahat.Web.Services.Sales;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace BinRahat.Tests;

/// <summary>Cart → checkout → COD code / JazzCash simulator → order emails and SMS, against the in-memory database.</summary>
public class CheckoutTests
{
    // ---------- Test doubles ----------

    private sealed class Visitor(string? userId = null) : ICurrentUserService
    {
        public string? UserId { get; set; } = userId;
        public string? Email => UserId is null ? null : "customer@example.com";
        public string? FullName => UserId is null ? null : "Ayesha Khan";
        public bool IsAuthenticated => UserId is not null;
        public bool IsInRole(string role) => false;
        public string AuditName => UserId ?? "guest";
    }

    private sealed class MemoryCartToken : ICartTokenStore
    {
        public Guid? Token;
        public Guid? Get() => Token;
        public void Set(Guid token) => Token = token;
    }

    private sealed class MemoryOrderAccess : IOrderAccessService
    {
        public readonly HashSet<string> Numbers = [];
        public void Grant(string orderNumber) => Numbers.Add(orderNumber);
        public bool HasAccess(string orderNumber) => Numbers.Contains(orderNumber);
    }

    private sealed class RecordingNotifications : INotificationService
    {
        public readonly List<SmsMessageDto> Sms = [];
        public readonly List<EmailMessageDto> Emails = [];
        public Task<NotificationResultDto> SendAsync(NotificationRequestDto request, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<NotificationResultDto> SendSmsAsync(SmsMessageDto message, CancellationToken ct = default)
        { Sms.Add(message); return Task.FromResult(NotificationResultDto.Logged("test")); }
        public Task<NotificationResultDto> SendEmailAsync(EmailMessageDto message, CancellationToken ct = default)
        { Emails.Add(message); return Task.FromResult(NotificationResultDto.Logged("test")); }
    }

    private sealed class FixedStoreSettings(decimal fee, decimal? freeAbove) : IStoreSettingService
    {
        public Task<StoreInfoDto> GetStoreInfoAsync(CancellationToken ct = default) =>
            Task.FromResult(new StoreInfoDto { ShippingFlatFee = fee, ShippingFreeAbove = freeAbove });
        public Task SetValueAsync(string key, string? value, CancellationToken ct = default) => Task.CompletedTask;
        public Task<ServiceResult> SaveStoreSettingsAsync(BinRahat.Web.Models.DTOs.Settings.StoreSettingsEditDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult> SaveAnnouncementAsync(string? text, CancellationToken ct = default) => throw new NotSupportedException();
    }

    private sealed class FakeAccounts : IAccountService
    {
        public RegisterDto? Registered;
        public Task<SignInResultDto> LoginAsync(LoginDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult<string>> RegisterCustomerAsync(RegisterDto dto, CancellationToken ct = default)
        { Registered = dto; return Task.FromResult(ServiceResult<string>.Success("new-user")); }
        public Task LogoutAsync() => Task.CompletedTask;
        public Task<PasswordResetRequestResultDto> SendPasswordResetAsync(string email, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ProfileDto?> GetProfileAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult> UpdateProfileAsync(UpdateProfileDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult> ChangePasswordAsync(ChangePasswordDto dto, CancellationToken ct = default) => throw new NotSupportedException();
    }

    private sealed class DevEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "BinRahat.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    /// <summary>All the real services wired over one in-memory database.</summary>
    private sealed class Bed
    {
        public readonly ApplicationDbContext Db;
        public readonly Visitor User = new();
        public readonly MemoryCartToken Token = new();
        public readonly MemoryOrderAccess Access = new();
        public readonly RecordingNotifications Messages = new();
        public readonly FakeAccounts Accounts = new();
        public readonly MovableClock Clock = new();
        public readonly PaymentSettings Payments = new() { SiteBaseUrl = "http://localhost:5050", UseSimulator = true };
        public readonly CartService Cart;
        public readonly OrderService Orders;
        public readonly PaymentSimulatorService Simulator;
        public int VariantId;

        public Bed(decimal fee = 250, decimal? freeAbove = 5000)
        {
            Db = TestHelpers.CreateContext(User);
            Payments.JazzCash.MerchantId = "SIMULATOR";
            Payments.JazzCash.Password = "pw";
            Payments.JazzCash.IntegritySalt = "salt";
            Payments.Easypaisa.StoreId = "1";
            Payments.Easypaisa.HashKey = "SIMULATORKEY0001";

            var mapper = TestHelpers.CreateMapper();
            var payOptions = new TestOptions<PaymentSettings>(Payments);
            var checkout = new TestOptions<CheckoutSettings>(new CheckoutSettings());
            var pricing = new PricingService(new DiscountCodeRepository(Db), new FixedStoreSettings(fee, freeAbove), TimeProvider.System);

            Cart = new CartService(new CartRepository(Db), new CartItemRepository(Db), new ProductVariantRepository(Db), pricing,
                Token, User, checkout, mapper);

            IPaymentGateway[] gateways =
            [
                new CashOnDeliveryGateway(payOptions), new JazzCashGateway(payOptions),
                new EasypaisaGateway(payOptions, new NoHttpClientFactory(), NullLogger<EasypaisaGateway>.Instance)
            ];
            var paymentService = new PaymentService(gateways, new PaymentTransactionRepository(Db), mapper, TimeProvider.System, NullLogger<PaymentService>.Instance);
            var otp = new OtpService(new OtpCodeRepository(Db), Messages, checkout, new TestOptions<SmsSettings>(new SmsSettings()), new DevEnvironment(), TimeProvider.System);
            var notifier = new OrderNotificationService(Messages, new FixedStoreSettings(fee, freeAbove), payOptions, NullLogger<OrderNotificationService>.Instance);

            Orders = new OrderService(new OrderRepository(Db), new OrderStatusHistoryRepository(Db), Cart, paymentService, otp, notifier,
                Access, Accounts, User, payOptions, checkout, mapper, Clock, NullLogger<OrderService>.Instance);
            Simulator = new PaymentSimulatorService(payOptions, new EphemeralDataProtectionProvider());

            SeedProduct(price: 2000, stock: 5);
        }

        private void SeedProduct(decimal price, int stock)
        {
            var category = new Category { Name = "Watches", Slug = "watches" };
            var product = new Product { Name = "Heritage Watch", Slug = "heritage-watch", Sku = "HW-1", Price = price, IsPublished = true, Category = category };
            var variant = new ProductVariant { Product = product, Sku = "HW-1-BLK", Title = "Black", StockQuantity = stock, IsDefault = true };
            Db.AddRange(category, product, variant);
            Db.SaveChanges();
            Db.ChangeTracker.Clear();
            VariantId = variant.Id;
        }

        public void AddCode(DiscountCode code) { Db.DiscountCodes.Add(code); Db.SaveChanges(); Db.ChangeTracker.Clear(); }

        public static PlaceOrderDto Checkout(PaymentMethod method) => new()
        {
            FullName = "Ayesha Khan", Email = "ayesha@example.com", Phone = "0300 1234567",
            AddressLine1 = "12 Mall Road", City = "Lahore", Province = "Punjab", PaymentMethod = method
        };
    }

    // ---------- Cart ----------

    [Fact]
    public async Task Adding_the_same_item_twice_adds_up_and_never_exceeds_stock()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 3);
        var result = await bed.Cart.AddAsync(bed.VariantId, 4);

        Assert.True(result.Succeeded);
        Assert.Equal(5, result.Data!.ItemCount); // stock is 5
        Assert.Single(result.Data.Lines);
        Assert.NotNull(bed.Token.Token);

        var full = await bed.Cart.AddAsync(bed.VariantId, 1);
        Assert.False(full.Succeeded);
    }

    [Fact]
    public async Task Delivery_is_a_flat_fee_until_the_free_delivery_amount()
    {
        var bed = new Bed(fee: 250, freeAbove: 5000);

        var one = (await bed.Cart.AddAsync(bed.VariantId, 1)).Data!;
        Assert.Equal(2000, one.Subtotal);
        Assert.Equal(250, one.ShippingFee);
        Assert.Equal(2250, one.GrandTotal);
        Assert.Equal(3000, one.AmountToFreeShipping);

        var three = (await bed.Cart.UpdateQuantityAsync(one.Lines[0].ItemId, 3)).Data!;
        Assert.Equal(6000, three.Subtotal);
        Assert.Equal(0, three.ShippingFee);
        Assert.Equal(6000, three.GrandTotal);
    }

    [Fact]
    public async Task Discount_codes_follow_their_rules()
    {
        var bed = new Bed(fee: 250, freeAbove: null);
        bed.AddCode(new DiscountCode { Code = "WELCOME10", Type = DiscountType.Percentage, Value = 10, MaximumDiscountAmount = 300 });
        bed.AddCode(new DiscountCode { Code = "FLAT500", Type = DiscountType.FixedAmount, Value = 500, MinimumOrderAmount = 5000 });
        bed.AddCode(new DiscountCode { Code = "OLD", Type = DiscountType.FixedAmount, Value = 100, EndsAt = DateTime.UtcNow.AddDays(-1) });
        await bed.Cart.AddAsync(bed.VariantId, 2); // Rs 4,000

        Assert.False((await bed.Cart.ApplyDiscountAsync("flat500")).Succeeded); // under the minimum
        Assert.Contains("expired", (await bed.Cart.ApplyDiscountAsync("OLD")).Errors[0]);

        var applied = await bed.Cart.ApplyDiscountAsync(" welcome10 ");
        Assert.True(applied.Succeeded);
        Assert.Equal("WELCOME10", applied.Data!.DiscountCode);
        Assert.Equal(300, applied.Data.DiscountTotal); // 10% = 400, capped at 300
        Assert.Equal(4000 - 300 + 250, applied.Data.GrandTotal);

        var removed = await bed.Cart.RemoveDiscountAsync();
        Assert.Equal(0, removed.Data!.DiscountTotal);
    }

    [Fact]
    public async Task A_guest_cart_moves_into_the_account_on_sign_in()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 2);

        bed.User.UserId = "customer-1";
        var cart = await bed.Cart.GetCartAsync();

        Assert.Equal(2, cart.ItemCount);
        Assert.Equal("customer-1", (await bed.Db.Carts.AsNoTracking().SingleAsync(c => c.Id == cart.CartId)).UserId);
    }

    // ---------- Cash on delivery ----------

    [Fact]
    public async Task Cash_on_delivery_order_is_placed_only_after_the_sms_code()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 2);

        var placed = await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.CashOnDelivery));
        Assert.True(placed.Succeeded, string.Join(", ", placed.Errors));
        Assert.True(placed.Data!.RequiresOtp);
        Assert.StartsWith("BR", placed.Data.OrderNumber);

        // Stock taken, cart emptied, nothing sent yet.
        Assert.Equal(3, (await bed.Db.ProductVariants.AsNoTracking().SingleAsync()).StockQuantity);
        Assert.True((await bed.Cart.GetCartAsync()).IsEmpty);
        Assert.Empty(bed.Messages.Emails);

        var sent = await bed.Orders.SendCodOtpAsync(placed.Data.OrderNumber);
        Assert.True(sent.Sent);
        Assert.Equal("0300 ***4567", sent.MaskedPhone);
        Assert.NotNull(sent.DevelopmentCode);

        var wrong = await bed.Orders.VerifyCodOtpAsync(placed.Data.OrderNumber, sent.DevelopmentCode == "000000" ? "111111" : "000000");
        Assert.False(wrong.Succeeded);
        Assert.Contains("tries left", wrong.Errors[0]);

        var right = await bed.Orders.VerifyCodOtpAsync(placed.Data.OrderNumber, sent.DevelopmentCode!);
        Assert.True(right.Succeeded);

        var order = await bed.Orders.GetForCustomerAsync(placed.Data.OrderNumber);
        Assert.True(order!.IsPhoneVerified);
        Assert.False(order.AwaitingVerification);
        Assert.Single(bed.Messages.Emails);
        Assert.Contains("received", bed.Messages.Emails[0].Subject);
        Assert.Contains(bed.Messages.Sms, s => s.Message.Contains("cash on delivery"));
    }

    [Fact]
    public async Task A_new_code_cannot_be_requested_straight_away()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var placed = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.CashOnDelivery))).Data!;

        Assert.True((await bed.Orders.SendCodOtpAsync(placed.OrderNumber)).Sent);
        var again = await bed.Orders.SendCodOtpAsync(placed.OrderNumber);
        Assert.False(again.Sent);
        Assert.True(again.ResendAfterSeconds > 0);
    }

    [Fact]
    public async Task Checkout_rejects_bad_details_and_empty_carts()
    {
        var bed = new Bed();
        Assert.Contains("empty", (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.CashOnDelivery))).Errors[0]);

        await bed.Cart.AddAsync(bed.VariantId, 1);
        var bad = Bed.Checkout(PaymentMethod.CashOnDelivery);
        bad.Phone = "042 111 222";
        bad.City = "";
        var result = await bed.Orders.PlaceOrderAsync(bad);
        Assert.Equal(2, result.Errors.Count);
    }

    // ---------- JazzCash and Easypaisa via the simulator ----------

    [Fact]
    public async Task JazzCash_payment_through_the_simulator_marks_the_order_paid()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var placed = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.JazzCash))).Data!;
        Assert.True(placed.RequiresRedirect);

        var start = await bed.Orders.StartPaymentAsync(placed.OrderNumber);
        Assert.True(start.Succeeded);
        Assert.Equal("http://localhost:5050/payments/simulator/jazzcash", start.Data!.RedirectUrl);
        Assert.True(bed.Simulator.Describe(PaymentMethod.JazzCash, start.Data.FormFields).SignatureValid);

        var answer = bed.Simulator.BuildJazzCashResult(start.Data.FormFields, approve: true)!;
        Assert.Equal("http://localhost:5050/payments/jazzcash/return", answer.RedirectUrl);

        var back = await bed.Orders.HandlePaymentReturnAsync(PaymentMethod.JazzCash, answer.FormFields);
        Assert.Equal(PaymentStatus.Paid, back.PaymentStatus);
        Assert.Equal(placed.OrderNumber, back.OrderNumber);

        var order = await bed.Orders.GetForCustomerAsync(placed.OrderNumber);
        Assert.Equal(PaymentStatus.Paid, order!.PaymentStatus);
        Assert.Single(bed.Messages.Emails);

        // A replayed callback changes nothing and sends nothing new.
        await bed.Orders.HandlePaymentReturnAsync(PaymentMethod.JazzCash, answer.FormFields);
        Assert.Single(bed.Messages.Emails);
    }

    [Fact]
    public async Task A_declined_or_forged_JazzCash_result_never_marks_the_order_paid()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var placed = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.JazzCash))).Data!;
        var start = (await bed.Orders.StartPaymentAsync(placed.OrderNumber)).Data!;

        var declined = bed.Simulator.BuildJazzCashResult(start.FormFields, approve: false)!;
        Assert.Equal(PaymentStatus.Failed, (await bed.Orders.HandlePaymentReturnAsync(PaymentMethod.JazzCash, declined.FormFields)).PaymentStatus);

        var forged = new Dictionary<string, string>(declined.FormFields) { ["pp_ResponseCode"] = "000" };
        Assert.NotEqual(PaymentStatus.Paid, (await bed.Orders.HandlePaymentReturnAsync(PaymentMethod.JazzCash, forged)).PaymentStatus);
        Assert.Empty(bed.Messages.Emails);

        // The customer can switch to cash on delivery instead.
        var cod = await bed.Orders.ChangePaymentMethodAsync(placed.OrderNumber, PaymentMethod.CashOnDelivery);
        Assert.True(cod.Data!.RequiresOtp);
    }

    [Fact]
    public async Task Easypaisa_payment_goes_through_its_confirm_step()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var placed = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.Easypaisa))).Data!;
        var start = (await bed.Orders.StartPaymentAsync(placed.OrderNumber)).Data!;

        // Step 1 → back to the store with an auth token.
        var tokenUrl = new Uri(bed.Simulator.BuildEasypaisaTokenRedirect(start.FormFields, approve: true)!);
        var tokenFields = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(tokenUrl.Query).ToDictionary(q => q.Key, q => q.Value.ToString());
        var step2 = await bed.Orders.HandlePaymentReturnAsync(PaymentMethod.Easypaisa, tokenFields);
        Assert.NotNull(step2.Continuation);
        Assert.EndsWith("/payments/simulator/easypaisa/confirm", step2.Continuation!.RedirectUrl);

        // Step 2 → final status.
        var finalUrl = new Uri(bed.Simulator.BuildEasypaisaCompleteRedirect(step2.Continuation.FormFields["auth_token"], step2.Continuation.FormFields["postBackURL"])!);
        var finalFields = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(finalUrl.Query).ToDictionary(q => q.Key, q => q.Value.ToString());
        var done = await bed.Orders.HandlePaymentReturnAsync(PaymentMethod.Easypaisa, finalFields);

        Assert.Equal(PaymentStatus.Paid, done.PaymentStatus);
        Assert.Equal(PaymentStatus.Paid, (await bed.Orders.GetForCustomerAsync(placed.OrderNumber))!.PaymentStatus);
    }

    // ---------- After the order ----------

    [Fact]
    public async Task Track_order_needs_the_right_phone_and_others_cannot_open_the_order()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var placed = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.CashOnDelivery))).Data!;

        Assert.NotNull(await bed.Orders.TrackAsync(placed.OrderNumber.ToLowerInvariant(), "+92 300 1234567"));
        Assert.Null(await bed.Orders.TrackAsync(placed.OrderNumber, "0321 7654321"));

        bed.Access.Numbers.Clear(); // another browser
        Assert.Null(await bed.Orders.GetForCustomerAsync(placed.OrderNumber));
    }

    [Fact]
    public async Task Admin_status_changes_notify_the_customer_and_cancelling_returns_stock()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 2);
        var placed = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.CashOnDelivery))).Data!;

        var confirmed = await bed.Orders.UpdateStatusAsync(new UpdateOrderStatusDto { OrderId = placed.OrderId, Status = OrderStatus.Confirmed });
        Assert.True(confirmed.Succeeded);
        var shipped = await bed.Orders.UpdateStatusAsync(new UpdateOrderStatusDto
        {
            OrderId = placed.OrderId, Status = OrderStatus.Shipped, CourierName = "TCS", TrackingNumber = "TCS123"
        });
        Assert.Equal("TCS123", shipped.Data!.TrackingNumber);
        Assert.Contains(bed.Messages.Sms, s => s.Message.Contains("TCS123"));
        Assert.Equal(["Order " + placed.OrderNumber + " is confirmed", "Order " + placed.OrderNumber + " is on its way"],
            bed.Messages.Emails.Select(e => e.Subject));

        var cancelled = await bed.Orders.UpdateStatusAsync(new UpdateOrderStatusDto { OrderId = placed.OrderId, Status = OrderStatus.Cancelled });
        Assert.True(cancelled.Succeeded);
        Assert.Equal(5, (await bed.Db.ProductVariants.AsNoTracking().SingleAsync()).StockQuantity);
        Assert.False((await bed.Orders.UpdateStatusAsync(new UpdateOrderStatusDto { OrderId = placed.OrderId, Status = OrderStatus.Delivered })).Succeeded);
    }

    [Fact]
    public async Task One_click_account_uses_the_order_details_and_claims_the_order()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var placed = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.CashOnDelivery))).Data!;

        var result = await bed.Orders.CreateAccountFromOrderAsync(placed.OrderNumber, "a-strong-password");

        Assert.True(result.Succeeded);
        Assert.Equal("ayesha@example.com", bed.Accounts.Registered!.Email);
        Assert.Equal("Ayesha Khan", bed.Accounts.Registered.FullName);
        Assert.Equal("new-user", (await bed.Db.Orders.AsNoTracking().SingleAsync()).UserId);
    }

    // ---------- Unconfirmed orders expire ----------

    private sealed class MovableClock : TimeProvider
    {
        public TimeSpan Offset;
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow + Offset;
    }

    [Fact]
    public async Task Unconfirmed_orders_are_cancelled_after_24_hours_and_their_stock_returns()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 2);
        var codNoCode = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.CashOnDelivery))).Data!;
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var unpaid = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.JazzCash))).Data!;
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var confirmedCod = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.CashOnDelivery))).Data!;
        var code = (await bed.Orders.SendCodOtpAsync(confirmedCod.OrderNumber)).DevelopmentCode!;
        Assert.True((await bed.Orders.VerifyCodOtpAsync(confirmedCod.OrderNumber, code)).Succeeded);
        Assert.Equal(1, (await bed.Db.ProductVariants.AsNoTracking().SingleAsync()).StockQuantity);

        // Not yet 24 hours: nothing happens.
        bed.Clock.Offset = TimeSpan.FromHours(23);
        Assert.Equal(0, await bed.Orders.CancelExpiredUnconfirmedAsync());

        bed.Clock.Offset = TimeSpan.FromHours(25);
        Assert.Equal(2, await bed.Orders.CancelExpiredUnconfirmedAsync());

        Assert.Equal(OrderStatus.Cancelled, (await bed.Orders.GetForCustomerAsync(codNoCode.OrderNumber))!.Status);
        Assert.Equal(OrderStatus.Cancelled, (await bed.Orders.GetForCustomerAsync(unpaid.OrderNumber))!.Status);
        Assert.Equal(OrderStatus.Pending, (await bed.Orders.GetForCustomerAsync(confirmedCod.OrderNumber))!.Status);
        Assert.Equal(4, (await bed.Db.ProductVariants.AsNoTracking().SingleAsync()).StockQuantity); // 2 + 1 back
        Assert.Equal(0, await bed.Orders.CancelExpiredUnconfirmedAsync()); // only once
    }

    [Fact]
    public async Task A_payment_arriving_after_the_order_expired_is_recorded_but_does_not_revive_it()
    {
        var bed = new Bed();
        await bed.Cart.AddAsync(bed.VariantId, 1);
        var placed = (await bed.Orders.PlaceOrderAsync(Bed.Checkout(PaymentMethod.JazzCash))).Data!;
        var start = (await bed.Orders.StartPaymentAsync(placed.OrderNumber)).Data!;

        bed.Clock.Offset = TimeSpan.FromHours(25);
        await bed.Orders.CancelExpiredUnconfirmedAsync();

        var answer = bed.Simulator.BuildJazzCashResult(start.FormFields, approve: true)!;
        var back = await bed.Orders.HandlePaymentReturnAsync(PaymentMethod.JazzCash, answer.FormFields);

        Assert.Contains("expired", back.Message);
        var order = await bed.Orders.GetForCustomerAsync(placed.OrderNumber);
        Assert.Equal(OrderStatus.Cancelled, order!.Status);
        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        Assert.Contains(order.History, h => h.Note!.Contains("Refund or reinstate"));
        Assert.Empty(bed.Messages.Emails);
    }
}
