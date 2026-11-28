using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.Entities.Sales;

/// <summary>
/// A placed order. Customer and address details are copied onto the order so it never
/// changes when a customer later edits their profile. Guests have no <see cref="UserId"/>.
/// </summary>
public class Order : BaseEntity
{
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
    public decimal ShippingFee { get; set; }
    public decimal GrandTotal { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    public PaymentMethod PaymentMethod { get; set; }

    public int? DiscountCodeId { get; set; }
    public string? DiscountCodeText { get; set; }
    public string? CustomerNote { get; set; }
    public string? CourierName { get; set; }
    public string? TrackingNumber { get; set; }
    public DateTime PlacedAt { get; set; }

    public ApplicationUser? User { get; set; }
    public DiscountCode? DiscountCode { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
    public ICollection<PaymentTransaction> Payments { get; set; } = new List<PaymentTransaction>();
}
