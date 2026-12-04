using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Catalog;

/// <summary>One value of a <see cref="CatalogAttribute"/>, with an optional swatch colour.</summary>
public class CatalogAttributeValue : BaseEntity
{
    public int CatalogAttributeId { get; set; }
    public string Value { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
    public int SortOrder { get; set; }

    public CatalogAttribute CatalogAttribute { get; set; } = null!;
}
