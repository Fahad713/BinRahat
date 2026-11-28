using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Models.ViewModels.Shop;

namespace BinRahat.Web.Models.ViewModels.Search;

/// <summary>/search?q=..&amp;sort=..&amp;page=.. as bound from the URL.</summary>
public class SearchQueryModel
{
    public const string DefaultSort = "relevance";

    public string? Q { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
}

/// <summary>The search results page.</summary>
public class SearchPageViewModel
{
    /// <summary>The words searched for (trimmed), empty when nothing was searched.</summary>
    public string Query { get; set; } = string.Empty;
    public string Sort { get; set; } = SearchQueryModel.DefaultSort;
    public List<SortOptionViewModel> SortOptions { get; set; } = [];

    public List<ProductCardViewModel> Products { get; set; } = [];
    public int TotalCount { get; set; }
    public int FirstItem { get; set; }
    public int LastItem { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public PagerViewModel Pager { get; set; } = new();

    /// <summary>Categories whose name matches, shown as chips.</summary>
    public List<CategoryLinkViewModel> Categories { get; set; } = [];
}

public class CategoryLinkViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

/// <summary>JSON for the live header search (GET /search/suggest?q=).</summary>
public class SearchSuggestionsViewModel
{
    public string Query { get; set; } = string.Empty;
    public List<SuggestedProductViewModel> Products { get; set; } = [];
    public List<CategoryLinkViewModel> Categories { get; set; } = [];
    public int Total { get; set; }
    public string SeeAllUrl { get; set; } = string.Empty;
}

public class SuggestedProductViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string? Was { get; set; }
    public string Image { get; set; } = string.Empty;
}
