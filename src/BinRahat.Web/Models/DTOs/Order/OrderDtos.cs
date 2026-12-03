using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Order;

/// <summary>Everything the checkout page needs: the cart, totals and the payment methods on offer.</summary>
public class CheckoutSummaryDto
{
    public CartDto Cart { get; set; } = new();
    public IReadOnlyList<PaymentMethodOptionDto> PaymentMethods { get; set; } = [];

    /// <summary>Pre-filled contact details for a signed-in customer.</summary>
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
}

/// <summary>What the customer typed on the checkout page.</summary>
public class PlaceOrderDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;

    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Province { get; set; }
    public string? PostalCode { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
    public string? CustomerNote { get; set; }
}

/// <summary>Result of placing an order: what the checkout must do next.</summary>
public class PlacedOrderDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public PaymentMethod PaymentMethod { get; set; }
    public decimal GrandTotal { get; set; }
    /// <summary>Cash on delivery: the customer must enter the text-message code next.</summary>
    public bool RequiresOtp { get; set; }
    /// <summary>JazzCash / Easypaisa: the customer is sent to the provider's page next.</summary>
    public bool RequiresRedirect { get; set; }
}

/// <summary>Outcome of sending a text-message code.</summary>
public class OtpSendResultDto
{
    public bool Sent { get; set; }
    /// <summary>Phone shown to the customer, e.g. 0300 ***4567.</summary>
    public string MaskedPhone { get; set; } = string.Empty;
    /// <summary>Seconds before "Send a new code" works again.</summary>
    public int ResendAfterSeconds { get; set; }
    public string? Error { get; set; }
    /// <summary>Development only (SMS LogOnly): the code itself, so the flow can be tried without a gateway.</summary>
    public string? DevelopmentCode { get; set; }
}

/// <summary>What happened when the customer came back from JazzCash or Easypaisa.</summary>
public class PaymentReturnResultDto
{
    public string? OrderNumber { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string Message { get; set; } = string.Empty;
    /// <summary>Easypaisa only: an extra step (auto-posted form) is needed before the final result.</summary>
    public PaymentInitiationResultDto? Continuation { get; set; }
}

/// <summary>One order with its lines and history: confirmation page, tracking and the admin.</summary>
public class OrderDetailDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;
    public bool IsPhoneVerified { get; set; }

    public string ShippingFullName { get; set; } = string.Empty;
    public string ShippingPhone { get; set; } = string.Empty;
    public string ShippingAddressLine1 { get; set; } = string.Empty;
    public string? ShippingAddressLine2 { get; set; }
    public string ShippingCity { get; set; } = string.Empty;
    public string? ShippingProvince { get; set; }
    public string? ShippingPostalCode { get; set; }

    public decimal Subtotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public string? DiscountCodeText { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal GrandTotal { get; set; }

    public OrderStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? CustomerNote { get; set; }
    public string? CourierName { get; set; }
    public string? TrackingNumber { get; set; }
    public DateTime PlacedAt { get; set; }

    public List<OrderLineDto> Lines { get; set; } = [];
    public List<OrderHistoryDto> History { get; set; } = [];

    /// <summary>COD order whose text-message code has not been entered yet.</summary>
    public bool AwaitingVerification => PaymentMethod == PaymentMethod.CashOnDelivery && !IsPhoneVerified && Status == OrderStatus.Pending;
    /// <summary>Online payment not received yet (customer can try again or switch to COD).</summary>
    public bool AwaitingPayment => PaymentMethod != PaymentMethod.CashOnDelivery && PaymentStatus != PaymentStatus.Paid && Status == OrderStatus.Pending;
}

public class OrderLineDto
{
    public int ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? VariantTitle { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderHistoryDto
{
    public OrderStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool CustomerNotified { get; set; }
}

/// <summary>One row of the admin orders list.</summary>
public class OrderSummaryDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public decimal GrandTotal { get; set; }
    public OrderStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public bool IsPhoneVerified { get; set; }
    public int ItemCount { get; set; }
    public DateTime PlacedAt { get; set; }
}

/// <summary>Admin: move an order to a new status (the customer is emailed and texted for Confirmed, Shipped, Delivered).</summary>
public class UpdateOrderStatusDto
{
    public int OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public string? Note { get; set; }
    public string? CourierName { get; set; }
    public string? TrackingNumber { get; set; }
}

/// <summary>Admin orders list filters. Dates are UTC bounds (from inclusive, to exclusive).</summary>
public class OrderAdminQueryDto
{
    public int Page { get; set; } = 1;
    public OrderStatus? Status { get; set; }
    public string? Search { get; set; }
    public PaymentMethod? Method { get; set; }
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
}
