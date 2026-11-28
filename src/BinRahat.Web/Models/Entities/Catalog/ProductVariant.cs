using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Catalog;

/// <summary>A sellable combination of option values (e.g. "Black / M") with its own SKU and stock.</summary>
public class ProductVariant : BaseEntity
{
    public int ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    /// <summary>Overrides the product price when set.</summary>
    public decimal? Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; } = 3;
    public int? ProductImageId { get; set; }
    public bool IsDefault { get; set; }

    public Product Product { get; set; } = null!;
    public ProductImage? Image { get; set; }
    public ICollection<ProductVariantOptionValue> OptionValues { get; set; } = new List<ProductVariantOptionValue>();
}
