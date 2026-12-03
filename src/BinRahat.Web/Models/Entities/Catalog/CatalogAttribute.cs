using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Catalog;

/// <summary>
/// A reusable option preset such as "Size" (S, M, L, XL) or "Colour" (Black, Tan...).
/// The product editor offers these so the same values are typed the same way on every product.
/// </summary>
public class CatalogAttribute : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public ICollection<CatalogAttributeValue> Values { get; set; } = new List<CatalogAttributeValue>();
}
