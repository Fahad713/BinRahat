using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Sales;

/// <summary>A line of an order. Name, SKU and price are snapshots taken when the order was placed.</summary>
public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? VariantTitle { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }

    public Order Order { get; set; } = null!;
    public ProductVariant ProductVariant { get; set; } = null!;
}
