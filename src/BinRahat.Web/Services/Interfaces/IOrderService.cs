using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// Checkout and orders. Flow:
/// <list type="number">
/// <item><see cref="PlaceOrderAsync"/> saves the order (stock is taken, cart emptied);</item>
/// <item>cash on delivery: <see cref="SendCodOtpAsync"/> then <see cref="VerifyCodOtpAsync"/>;
///       JazzCash / Easypaisa: <see cref="StartPaymentAsync"/> then <see cref="HandlePaymentReturnAsync"/>;</item>
/// <item>once verified or paid the order counts as placed and the customer gets the "order placed" email and SMS.</item>
/// </list>
/// </summary>
public interface IOrderService
{
    Task<CheckoutSummaryDto> GetCheckoutSummaryAsync(CancellationToken ct = default);

    Task<ServiceResult<PlacedOrderDto>> PlaceOrderAsync(PlaceOrderDto dto, CancellationToken ct = default);

    // ---------- Cash on delivery ----------
    Task<OtpSendResultDto> SendCodOtpAsync(string orderNumber, CancellationToken ct = default);
    Task<ServiceResult> VerifyCodOtpAsync(string orderNumber, string code, CancellationToken ct = default);

    // ---------- Online payment ----------
    /// <summary>Switch an unpaid order to another method (e.g. JazzCash failed → cash on delivery).</summary>
    Task<ServiceResult<PlacedOrderDto>> ChangePaymentMethodAsync(string orderNumber, PaymentMethod method, CancellationToken ct = default);

    /// <summary>The form the browser auto-posts to the provider's payment page.</summary>
    Task<ServiceResult<PaymentInitiationResultDto>> StartPaymentAsync(string orderNumber, CancellationToken ct = default);

    /// <summary>The customer came back from the provider: check the result and update the order.</summary>
    Task<PaymentReturnResultDto> HandlePaymentReturnAsync(PaymentMethod method, IReadOnlyDictionary<string, string> fields, CancellationToken ct = default);

    // ---------- Customer pages ----------
    /// <summary>The order, if this browser placed it or it belongs to the signed-in customer.</summary>
    Task<OrderDetailDto?> GetForCustomerAsync(string orderNumber, CancellationToken ct = default);

    /// <summary>Track order: both the order number and the phone used must match.</summary>
    Task<OrderDetailDto?> TrackAsync(string orderNumber, string phone, CancellationToken ct = default);

    /// <summary>One-click account from the confirmation page (name, email and phone come from the order).</summary>
    Task<ServiceResult> CreateAccountFromOrderAsync(string orderNumber, string password, CancellationToken ct = default);

    // ---------- Admin ----------
    Task<PagedResultDto<OrderSummaryDto>> GetPageAsync(int page, OrderStatus? status, string? search, CancellationToken ct = default);

    /// <summary>Admin list with every filter: status, search, payment method and dates.</summary>
    Task<PagedResultDto<OrderSummaryDto>> GetPageAsync(OrderAdminQueryDto query, CancellationToken ct = default);

    /// <summary>Cash on delivery: the courier has handed over the cash, so the order is marked paid (noted in its history).</summary>
    Task<ServiceResult> MarkPaidAsync(int orderId, CancellationToken ct = default);

    // ---------- Customer account ----------
    /// <summary>The signed-in customer's orders, newest first.</summary>
    Task<PagedResultDto<OrderSummaryDto>> GetMyOrdersAsync(int page, int pageSize = 10, CancellationToken ct = default);
    Task<OrderDetailDto?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Changes the status; Confirmed, Shipped and Delivered email and text the customer. Cancelled puts stock back.</summary>
    Task<ServiceResult<OrderDetailDto>> UpdateStatusAsync(UpdateOrderStatusDto dto, CancellationToken ct = default);

    // ---------- Housekeeping ----------
    /// <summary>
    /// Cancels orders still waiting for their text-message code or online payment after
    /// "Checkout:UnconfirmedOrderExpiryHours" and puts their stock back. Returns how many were cancelled.
    /// </summary>
    Task<int> CancelExpiredUnconfirmedAsync(CancellationToken ct = default);
}
