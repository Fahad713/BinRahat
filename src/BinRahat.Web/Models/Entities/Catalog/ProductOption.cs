using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Catalog;

/// <summary>An option of a product, e.g. "Size" or "Colour".</summary>
public class ProductOption : BaseEntity
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public Product Product { get; set; } = null!;
    public ICollection<ProductOptionValue> Values { get; set; } = new List<ProductOptionValue>();
}
