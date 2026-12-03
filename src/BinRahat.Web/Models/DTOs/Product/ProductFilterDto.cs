namespace BinRahat.Web.Models.DTOs.Product;

public enum ProductSort
{
    Featured,
    Newest,
    PriceLowToHigh,
    PriceHighToLow,
    TopRated,
    NameAToZ,
    /// <summary>Search only: name matches first.</summary>
    Relevance
}

/// <summary>
/// Shop, category and search criteria. Every list is "any of" (OR) within itself;
/// different filters combine with AND.
/// </summary>
public class ProductFilterDto
{
    /// <summary>The category the page is on (from the URL). Includes its sub-categories.</summary>
    public string? ScopeCategorySlug { get; set; }

    /// <summary>Search words, matched against name, description, category and brand.</summary>
    public string? Query { get; set; }

    public List<string> Categories { get; set; } = [];
    public List<string> Brands { get; set; } = [];
    public List<string> Sizes { get; set; } = [];
    public List<string> Colours { get; set; } = [];
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    /// <summary>true = only in stock, false = only sold out, null = both.</summary>
    public bool? InStock { get; set; }

    public bool OnSaleOnly { get; set; }
    public bool NewArrivalsOnly { get; set; }
    public bool FeaturedOnly { get; set; }

    /// <summary>Only these products (e.g. the wishlist). Empty = no limit.</summary>
    public List<int> ProductIds { get; set; } = [];

    /// <summary>Leave out this product (used for "related").</summary>
    public int? ExcludeProductId { get; set; }

    public ProductSort Sort { get; set; } = ProductSort.Featured;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}
