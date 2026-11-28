namespace BinRahat.Web.Models.ViewModels.Cart;

/// <summary>The cart as the drawer and the cart page show it. Money is already formatted (PKR).</summary>
public class CartViewModel
{
    public List<CartLineViewModel> Lines { get; set; } = [];

    /// <summary>Total pieces, shown on the bag icon and in the drawer heading.</summary>
    public int ItemCount { get; set; }
    public string SubtotalText { get; set; } = string.Empty;

    public string? DiscountCode { get; set; }
    public bool HasDiscount { get; set; }
    public string DiscountTotalText { get; set; } = string.Empty;
    /// <summary>Why the applied code gives no discount right now (e.g. minimum not reached).</summary>
    public string? DiscountMessage { get; set; }

    /// <summary>"Free" or the delivery fee, e.g. "Rs 250".</summary>
    public string ShippingText { get; set; } = string.Empty;
    public bool IsFreeShipping { get; set; }

    /// <summary>True when the store gives free delivery above some amount.</summary>
    public bool HasFreeShippingOffer { get; set; }
    public string? FreeShippingAboveText { get; set; }
    /// <summary>"Rs 1,200" still to spend for free delivery; null once unlocked (or never free).</summary>
    public string? AmountToFreeShippingText { get; set; }
    /// <summary>0 to 100, how far along the free delivery bar is.</summary>
    public int FreeShippingPercent { get; set; }

    public string GrandTotalText { get; set; } = string.Empty;

    public List<string> Warnings { get; set; } = [];
    public bool IsEmpty { get; set; }
    public bool CanCheckout { get; set; }
    public bool HasUnavailableItems { get; set; }
}

public class CartLineViewModel
{
    public int ItemId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductUrl { get; set; } = string.Empty;
    /// <summary>e.g. "Black / M"; null for single-variant products.</summary>
    public string? VariantTitle { get; set; }
    public string ImageUrl { get; set; } = string.Empty;

    public string UnitPriceText { get; set; } = string.Empty;
    /// <summary>The old price when on sale, otherwise null.</summary>
    public string? CompareAtPriceText { get; set; }
    public string LineTotalText { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public int MaxQuantity { get; set; }
    public bool CanDecrease { get; set; }
    public bool CanIncrease { get; set; }
    public bool IsAvailable { get; set; }
}
