using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Services.Common;

/// <summary>Customer-facing words for order and payment states (used by AutoMapper profiles for ViewModels).</summary>
public static class OrderDisplay
{
    public static string Status(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Order placed",
        OrderStatus.Confirmed => "Confirmed",
        OrderStatus.Processing => "Being prepared",
        OrderStatus.Shipped => "Shipped",
        OrderStatus.Delivered => "Delivered",
        OrderStatus.Cancelled => "Cancelled",
        OrderStatus.Returned => "Returned",
        _ => status.ToString()
    };

    /// <summary>CSS modifier for the existing .tag component: ok, warn, err, info or mute.</summary>
    public static string StatusTone(OrderStatus status) => status switch
    {
        OrderStatus.Delivered => "ok",
        OrderStatus.Shipped or OrderStatus.Confirmed or OrderStatus.Processing => "info",
        OrderStatus.Cancelled or OrderStatus.Returned => "err",
        _ => "warn"
    };

    public static string PaymentMethod(PaymentMethod method) => method switch
    {
        Models.Enums.PaymentMethod.CashOnDelivery => "Cash on delivery",
        Models.Enums.PaymentMethod.JazzCash => "JazzCash",
        Models.Enums.PaymentMethod.Easypaisa => "Easypaisa",
        _ => method.ToString()
    };

    public static string PaymentStatus(PaymentStatus status) => status switch
    {
        Models.Enums.PaymentStatus.Unpaid => "Not paid yet",
        Models.Enums.PaymentStatus.Pending => "Waiting for payment",
        Models.Enums.PaymentStatus.Paid => "Paid",
        Models.Enums.PaymentStatus.Failed => "Payment failed",
        Models.Enums.PaymentStatus.Refunded => "Refunded",
        _ => status.ToString()
    };

    /// <summary>The customer journey shown as a timeline on tracking and confirmation pages.</summary>
    public static readonly OrderStatus[] Journey = [OrderStatus.Pending, OrderStatus.Confirmed, OrderStatus.Shipped, OrderStatus.Delivered];
}
