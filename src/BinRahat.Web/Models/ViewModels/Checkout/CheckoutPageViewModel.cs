using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.ViewModels.Checkout;

/// <summary>GET /checkout: the three-step form plus the order summary aside.</summary>
public class CheckoutPageViewModel
{
    public CheckoutFormViewModel Form { get; set; } = new();
    public CheckoutSummaryViewModel Summary { get; set; } = new();
    public List<PaymentMethodOptionViewModel> PaymentMethods { get; set; } = [];
}

/// <summary>The cart as the checkout shows it, every amount already formatted.</summary>
public class CheckoutSummaryViewModel
{
    public List<CheckoutLineViewModel> Lines { get; set; } = [];
    public int ItemCount { get; set; }

    public string SubtotalText { get; set; } = string.Empty;
    public bool HasDiscount { get; set; }
    public string? DiscountCode { get; set; }
    /// <summary>e.g. "- Rs 300".</summary>
    public string? DiscountText { get; set; }
    /// <summary>Why an applied code no longer works (e.g. minimum not reached).</summary>
    public string? DiscountMessage { get; set; }

    public bool IsFreeDelivery { get; set; }
    /// <summary>"Free" or "Rs 250".</summary>
    public string DeliveryText { get; set; } = string.Empty;
    /// <summary>"Add Rs 3,000 more for free delivery", or null.</summary>
    public string? FreeDeliveryHint { get; set; }

    public string GrandTotalText { get; set; } = string.Empty;
    public List<string> Warnings { get; set; } = [];
    public bool CanCheckout { get; set; }
    public bool HasUnavailableLines { get; set; }
}

public class CheckoutLineViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public string? VariantTitle { get; set; }
    public string Url { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string UnitPriceText { get; set; } = string.Empty;
    public string LineTotalText { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

/// <summary>One payment radio card.</summary>
public class PaymentMethodOptionViewModel
{
    public PaymentMethod Method { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsSandbox { get; set; }
    public bool RequiresRedirect { get; set; }
}
