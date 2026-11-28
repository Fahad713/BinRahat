using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BinRahat.Web.Models.ViewModels.Orders;

/// <summary>One step of the order journey (placed, confirmed, shipped, delivered).</summary>
public class OrderTimelineStepViewModel
{
    public string Label { get; set; } = string.Empty;
    /// <summary>When the order reached this step, in Pakistan time (null when not reached or unknown).</summary>
    public string? DateText { get; set; }
    public bool IsReached { get; set; }
    /// <summary>The latest step reached (highlighted).</summary>
    public bool IsCurrent { get; set; }
}

/// <summary>One product line of an order.</summary>
public class OrderLineViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public string? VariantTitle { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string UnitPriceText { get; set; } = string.Empty;
    public string LineTotalText { get; set; } = string.Empty;
}

/// <summary>The order confirmation page: thank you, journey, lines, totals, address and payment.</summary>
public class OrderConfirmationViewModel
{
    public string OrderNumber { get; set; } = string.Empty;
    public string PlacedAtText { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? Email { get; set; }

    public string StatusText { get; set; } = string.Empty;
    public string StatusTone { get; set; } = string.Empty;
    /// <summary>Cancelled or returned: the journey is shown greyed out with a note.</summary>
    public bool IsClosed { get; set; }
    public List<OrderTimelineStepViewModel> Timeline { get; set; } = [];

    public List<OrderLineViewModel> Lines { get; set; } = [];
    public int ItemCount { get; set; }
    public string SubtotalText { get; set; } = string.Empty;
    public bool HasDiscount { get; set; }
    public string DiscountText { get; set; } = string.Empty;
    public string? DiscountCodeText { get; set; }
    public string ShippingText { get; set; } = string.Empty;
    public string GrandTotalText { get; set; } = string.Empty;

    public string ShippingFullName { get; set; } = string.Empty;
    public string ShippingPhoneText { get; set; } = string.Empty;
    /// <summary>Street lines, then "City, Province PostalCode".</summary>
    public List<string> AddressLines { get; set; } = [];
    public string? CustomerNote { get; set; }

    public string PaymentMethodText { get; set; } = string.Empty;
    public string PaymentStatusText { get; set; } = string.Empty;
    public string PaymentStatusTone { get; set; } = string.Empty;
    public bool IsCashOnDelivery { get; set; }
    public bool AwaitingVerification { get; set; }
    public bool AwaitingPayment { get; set; }

    public string VerifyUrl { get; set; } = string.Empty;
    public string PayUrl { get; set; } = string.Empty;
    public string SwitchToCodUrl { get; set; } = string.Empty;
    public string CreateAccountUrl { get; set; } = string.Empty;
    public string TrackUrl { get; set; } = string.Empty;

    // ---------- Set by the controller ----------
    /// <summary>Message from the payment return (TempData["PaymentMessage"]).</summary>
    public string? PaymentMessage { get; set; }
    /// <summary>Guest with an email on the order: offer the one-click account.</summary>
    public bool ShowAccountOffer { get; set; }
    public CreateAccountFromOrderViewModel Account { get; set; } = new();
}

/// <summary>"Save your details for next time": the password for the one-click account.</summary>
public class CreateAccountFromOrderViewModel
{
    /// <summary>Shown only (the account uses the email on the order).</summary>
    [BindNever]
    public string? Email { get; set; }

    [BindNever]
    public string ActionUrl { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please choose a password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Your password needs at least 8 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "Choose a password")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Track your order: the lookup form and, after a search, the result.</summary>
public class TrackOrderViewModel
{
    [Required(ErrorMessage = "Please enter your order number.")]
    [StringLength(40, ErrorMessage = "That order number looks too long.")]
    [Display(Name = "Order number")]
    public string OrderNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the mobile number used for the order.")]
    [StringLength(20, ErrorMessage = "That mobile number looks too long.")]
    [Display(Name = "Mobile number")]
    public string Phone { get; set; } = string.Empty;

    /// <summary>True after a search that matched nothing.</summary>
    [BindNever]
    public bool NotFound { get; set; }

    [BindNever]
    public TrackedOrderViewModel? Result { get; set; }
}

/// <summary>What the tracking page shows about a found order (no address beyond the city).</summary>
public class TrackedOrderViewModel
{
    public string OrderNumber { get; set; } = string.Empty;
    public string PlacedAtText { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string StatusTone { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
    public List<OrderTimelineStepViewModel> Timeline { get; set; } = [];
    public string? CourierName { get; set; }
    public string? TrackingNumber { get; set; }
    public List<OrderLineViewModel> Lines { get; set; } = [];
    public int ItemCount { get; set; }
    public string GrandTotalText { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public string PaymentMethodText { get; set; } = string.Empty;
    public string PaymentStatusText { get; set; } = string.Empty;
    public string PaymentStatusTone { get; set; } = string.Empty;
}
