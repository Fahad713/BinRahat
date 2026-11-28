namespace BinRahat.Web.Models.DTOs.Product;

/// <summary>What a product card needs: name, prices, two photos, stock and colour swatches.</summary>
public class ProductCardDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public string? PrimaryImageUrl { get; set; }
    public string? PrimaryImageAlt { get; set; }
    public string? SecondImageUrl { get; set; }
    public bool IsNewArrival { get; set; }
    public bool IsFeatured { get; set; }
    public bool InStock { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<SwatchDto> Swatches { get; set; } = [];

    /// <summary>Set by the service for the signed-in customer.</summary>
    public bool IsWishlisted { get; set; }
}

public class SwatchDto
{
    public string Name { get; set; } = string.Empty;
    public string? Hex { get; set; }
}
