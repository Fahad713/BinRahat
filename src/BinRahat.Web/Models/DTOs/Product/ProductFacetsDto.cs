namespace BinRahat.Web.Models.DTOs.Product;

/// <summary>
/// Filter options built from the real catalogue, each with how many products match.
/// Each group's counts apply every other active filter, but not its own, so choosing
/// "Black" never hides "Brown".
/// </summary>
public class ProductFacetsDto
{
    public List<FacetOptionDto> Categories { get; set; } = [];
    public List<FacetOptionDto> Brands { get; set; } = [];
    public List<FacetOptionDto> Sizes { get; set; } = [];
    public List<FacetOptionDto> Colours { get; set; } = [];
    public decimal PriceMin { get; set; }
    public decimal PriceMax { get; set; }
    public int InStockCount { get; set; }
    public int OutOfStockCount { get; set; }
}

public class FacetOptionDto
{
    /// <summary>The value sent back in the filter (a slug, size or colour name).</summary>
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public string? Hex { get; set; }
}
