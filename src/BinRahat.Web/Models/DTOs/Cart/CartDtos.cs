namespace BinRahat.Web.Models.DTOs.Cart;

/// <summary>The customer's cart with every total worked out (PKR). Used by the drawer, cart page and checkout.</summary>
public class CartDto
{
    public int CartId { get; set; }
    public List<CartLineDto> Lines { get; set; } = [];

    /// <summary>Total number of pieces (sum of quantities) shown on the bag icon.</summary>
    public int ItemCount { get; set; }
    public decimal Subtotal { get; set; }

    /// <summary>The code the customer applied (null when none).</summary>
    public string? DiscountCode { get; set; }
    /// <summary>Set while the applied code is valid (used to count its uses when the order is placed).</summary>
    public int? DiscountCodeId { get; set; }
    public decimal DiscountTotal { get; set; }
    /// <summary>Why an applied code no longer gives a discount (e.g. minimum not reached).</summary>
    public string? DiscountMessage { get; set; }

    public decimal ShippingFee { get; set; }
    /// <summary>Order amount (after discount) from which delivery is free; null = never free.</summary>
    public decimal? FreeShippingAbove { get; set; }
    /// <summary>How much more to spend for free delivery (0 when already free or never free).</summary>
    public decimal AmountToFreeShipping { get; set; }
    public decimal GrandTotal { get; set; }

    /// <summary>Notes such as "Only 2 left, quantity reduced".</summary>
    public List<string> Warnings { get; set; } = [];

    public bool IsEmpty => Lines.Count == 0;
    /// <summary>False when a line is sold out or no longer for sale.</summary>
    public bool CanCheckout => Lines.Count > 0 && Lines.All(l => l.IsAvailable);
}

public class CartLineDto
{
    public int ItemId { get; set; }
    public int ProductVariantId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSlug { get; set; } = string.Empty;
    /// <summary>e.g. "Black / M"; null for single-variant products.</summary>
    public string? VariantTitle { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public int StockQuantity { get; set; }
    /// <summary>Highest quantity the customer may choose (stock and the per-line limit).</summary>
    public int MaxQuantity { get; set; }
    /// <summary>False when sold out or the product was unpublished.</summary>
    public bool IsAvailable { get; set; }
}

/// <summary>A discount code that passed every rule, and how much it takes off.</summary>
public class AppliedDiscountDto
{
    public int DiscountCodeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}
