using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Catalog;

/// <summary>A value of an option, e.g. "M" or "Black" (with an optional swatch colour).</summary>
public class ProductOptionValue : BaseEntity
{
    public int ProductOptionId { get; set; }
    public string Value { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
    public int SortOrder { get; set; }

    public ProductOption ProductOption { get; set; } = null!;
    public ICollection<ProductVariantOptionValue> VariantOptionValues { get; set; } = new List<ProductVariantOptionValue>();
}
