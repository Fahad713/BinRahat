using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Catalog;

/// <summary>Links a variant to the option values that define it.</summary>
public class ProductVariantOptionValue : BaseEntity
{
    public int ProductVariantId { get; set; }
    public int ProductOptionValueId { get; set; }

    public ProductVariant ProductVariant { get; set; } = null!;
    public ProductOptionValue ProductOptionValue { get; set; } = null!;
}
