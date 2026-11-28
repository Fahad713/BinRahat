using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Models.DTOs.Product;

/// <summary>A shop / category / search page: the products, the filter options and the category in scope.</summary>
public class ProductListingDto
{
    public PagedResultDto<ProductCardDto> Products { get; set; } = new();
    public ProductFacetsDto Facets { get; set; } = new();
    /// <summary>The category from the URL, or null for the whole shop.</summary>
    public CategoryDto? ScopeCategory { get; set; }
    public CategoryDto? ScopeParentCategory { get; set; }
    public ProductFilterDto Filter { get; set; } = new();
}

/// <summary>One line of the live search drop-down.</summary>
public class ProductSuggestionDto
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public string? ImageUrl { get; set; }
}

public class SearchSuggestionsDto
{
    public string Query { get; set; } = string.Empty;
    public List<ProductSuggestionDto> Products { get; set; } = [];
    public List<CategoryDto> Categories { get; set; } = [];
    public int TotalProducts { get; set; }
}
