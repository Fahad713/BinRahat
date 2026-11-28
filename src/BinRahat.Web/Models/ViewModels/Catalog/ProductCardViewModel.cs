namespace BinRahat.Web.Models.ViewModels.Catalog;

/// <summary>One product card (homepage, shop, search, related). Rendered by Views/Shared/Catalog/_ProductCard.cshtml.</summary>
public class ProductCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public decimal Price { get; set; }
    public string PriceText { get; set; } = string.Empty;
    public string? CompareAtPriceText { get; set; }
    public bool IsOnSale { get; set; }
    public int DiscountPercent { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string ImageAlt { get; set; } = string.Empty;
    public string? SecondImageUrl { get; set; }
    public bool IsNewArrival { get; set; }
    public bool IsSoldOut { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public bool IsWishlisted { get; set; }
    public List<SwatchViewModel> Swatches { get; set; } = [];
}

public class SwatchViewModel
{
    public string Name { get; set; } = string.Empty;
    public string? Hex { get; set; }
}
