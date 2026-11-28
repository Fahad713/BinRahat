using BinRahat.Web.Models.ViewModels.Catalog;

namespace BinRahat.Web.Models.ViewModels.Shop;

/// <summary>The shop (/shop) and category (/shop/{slug}) page.</summary>
public class ShopPageViewModel
{
    /// <summary>The h1: the category name, or "The Collection".</summary>
    public string Heading { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string? BannerImageUrl { get; set; }

    /// <summary>"/shop" or "/shop/{slug}": the clean URL every filter link starts from.</summary>
    public string BasePath { get; set; } = "/shop";
    public bool IsAllProducts { get; set; }

    public List<BreadcrumbViewModel> Breadcrumbs { get; set; } = [];
    /// <summary>The top-level category photos (only on /shop).</summary>
    public List<CategoryTileViewModel> CategoryTiles { get; set; } = [];

    public List<ProductCardViewModel> Products { get; set; } = [];
    public int TotalCount { get; set; }
    public int FirstItem { get; set; }
    public int LastItem { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }

    /// <summary>The filters as applied (cleaned by the service).</summary>
    public ShopQueryModel Query { get; set; } = new();
    public ShopFacetsViewModel Facets { get; set; } = new();
    public List<ActiveFilterViewModel> ActiveFilters { get; set; } = [];
    public List<SortOptionViewModel> SortOptions { get; set; } = [];
    public PagerViewModel Pager { get; set; } = new();
}

public class BreadcrumbViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class CategoryTileViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}

/// <summary>Filter options with counts from the real catalogue.</summary>
public class ShopFacetsViewModel
{
    public List<FacetOptionViewModel> Categories { get; set; } = [];
    public List<FacetOptionViewModel> Brands { get; set; } = [];
    public List<FacetOptionViewModel> Sizes { get; set; } = [];
    public List<FacetOptionViewModel> Colours { get; set; } = [];
    /// <summary>Price slider bounds, rounded out to the nearest Rs 100.</summary>
    public int PriceMin { get; set; }
    public int PriceMax { get; set; }
    public string PriceMinText { get; set; } = string.Empty;
    public string PriceMaxText { get; set; } = string.Empty;
    public int InStockCount { get; set; }
    public int OutOfStockCount { get; set; }
}

public class FacetOptionViewModel
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public string? Hex { get; set; }
    public bool IsSelected { get; set; }
}

/// <summary>A removable chip above the results ("Size: M ✕").</summary>
public class ActiveFilterViewModel
{
    public string Label { get; set; } = string.Empty;
    public string RemoveUrl { get; set; } = string.Empty;
}

public class SortOptionViewModel
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}
