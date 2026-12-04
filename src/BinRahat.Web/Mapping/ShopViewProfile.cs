using AutoMapper;
using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Models.ViewModels.Search;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>
/// Shop, category and search pages: query string ↔ <see cref="ProductFilterDto"/>, listing DTOs → page ViewModels,
/// and the live search JSON.
/// </summary>
public class ShopViewProfile : Profile
{
    public const int PageSize = 12;
    public const string AllProductsHeading = "The Collection";
    public const string AllProductsDescription = "Clothing, watches and accessories, chosen for quality and made to last.";

    /// <summary>URL value, sort, label for the shop sort menu (first = default).</summary>
    public static readonly (string Value, ProductSort Sort, string Label)[] ShopSorts =
    [
        ("featured", ProductSort.Featured, "Featured"),
        ("newest", ProductSort.Newest, "Newest"),
        ("price-asc", ProductSort.PriceLowToHigh, "Price, low to high"),
        ("price-desc", ProductSort.PriceHighToLow, "Price, high to low"),
        ("top-rated", ProductSort.TopRated, "Top rated"),
        ("name", ProductSort.NameAToZ, "Name, A–Z")
    ];

    /// <summary>URL value, sort, label for the search sort menu (first = default).</summary>
    public static readonly (string Value, ProductSort Sort, string Label)[] SearchSorts =
    [
        ("relevance", ProductSort.Relevance, "Most relevant"),
        ("price-asc", ProductSort.PriceLowToHigh, "Price, low to high"),
        ("price-desc", ProductSort.PriceHighToLow, "Price, high to low"),
        ("newest", ProductSort.Newest, "Newest")
    ];

    public ShopViewProfile()
    {
        // ---------- Shop query string ↔ filter ----------
        CreateMap<ShopQueryModel, ProductFilterDto>()
            .ForMember(d => d.ProductIds, o => o.Ignore())
            .ForMember(d => d.Categories, o => o.MapFrom(s => s.Category))
            .ForMember(d => d.Brands, o => o.MapFrom(s => s.Brand))
            .ForMember(d => d.Sizes, o => o.MapFrom(s => s.Size))
            .ForMember(d => d.Colours, o => o.MapFrom(s => s.Colour))
            .ForMember(d => d.MinPrice, o => o.MapFrom(s => s.Min))
            .ForMember(d => d.MaxPrice, o => o.MapFrom(s => s.Max))
            .ForMember(d => d.InStock, o => o.MapFrom(s => StockFromUrl(s.Stock)))
            .ForMember(d => d.OnSaleOnly, o => o.MapFrom(s => s.Sale == "1"))
            .ForMember(d => d.NewArrivalsOnly, o => o.MapFrom(s => s.New == "1"))
            .ForMember(d => d.Sort, o => o.MapFrom(s => SortFromUrl(s.Sort, ShopSorts)))
            .ForMember(d => d.PageSize, o => o.MapFrom(_ => PageSize))
            .ForMember(d => d.ScopeCategorySlug, o => o.Ignore())
            .ForMember(d => d.Query, o => o.Ignore())
            .ForMember(d => d.FeaturedOnly, o => o.Ignore())
            .ForMember(d => d.ExcludeProductId, o => o.Ignore());

        CreateMap<ProductFilterDto, ShopQueryModel>()
            .ForMember(d => d.Category, o => o.MapFrom(s => s.Categories))
            .ForMember(d => d.Brand, o => o.MapFrom(s => s.Brands))
            .ForMember(d => d.Size, o => o.MapFrom(s => s.Sizes))
            .ForMember(d => d.Colour, o => o.MapFrom(s => s.Colours))
            .ForMember(d => d.Min, o => o.MapFrom(s => s.MinPrice))
            .ForMember(d => d.Max, o => o.MapFrom(s => s.MaxPrice))
            .ForMember(d => d.Stock, o => o.MapFrom(s => StockToUrl(s.InStock)))
            .ForMember(d => d.Sale, o => o.MapFrom(s => s.OnSaleOnly ? "1" : null))
            .ForMember(d => d.New, o => o.MapFrom(s => s.NewArrivalsOnly ? "1" : null))
            .ForMember(d => d.Sort, o => o.MapFrom(s => SortToUrl(s.Sort, ShopSorts)));

        // ---------- Shop page ----------
        CreateMap<FacetOptionDto, FacetOptionViewModel>()
            .ForMember(d => d.IsSelected, o => o.Ignore());

        CreateMap<ProductFacetsDto, ShopFacetsViewModel>()
            .ForMember(d => d.PriceMin, o => o.MapFrom(s => (int)(Math.Floor(s.PriceMin / 100m) * 100)))
            .ForMember(d => d.PriceMax, o => o.MapFrom(s => (int)(Math.Ceiling(s.PriceMax / 100m) * 100)))
            .ForMember(d => d.PriceMinText, o => o.MapFrom(s => MoneyFormatter.Format(Math.Floor(s.PriceMin / 100m) * 100)))
            .ForMember(d => d.PriceMaxText, o => o.MapFrom(s => MoneyFormatter.Format(Math.Ceiling(s.PriceMax / 100m) * 100)));

        CreateMap<CategoryDto, CategoryTileViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => CategoryUrl(s.Slug)))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.ImageUrl ?? CatalogViewProfile.PlaceholderImage));

        CreateMap<ProductListingDto, ShopPageViewModel>()
            .ForMember(d => d.Heading, o => o.MapFrom(s => s.ScopeCategory == null ? AllProductsHeading : s.ScopeCategory.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => PageDescription(s)))
            .ForMember(d => d.MetaTitle, o => o.MapFrom(s => MetaTitle(s)))
            .ForMember(d => d.MetaDescription, o => o.MapFrom(s => MetaDescription(s)))
            .ForMember(d => d.BannerImageUrl, o => o.MapFrom(s => s.ScopeCategory == null ? null : s.ScopeCategory.BannerImageUrl))
            .ForMember(d => d.BasePath, o => o.MapFrom(s => s.ScopeCategory == null ? "/shop" : CategoryUrl(s.ScopeCategory.Slug)))
            .ForMember(d => d.IsAllProducts, o => o.MapFrom(s => s.ScopeCategory == null))
            .ForMember(d => d.Breadcrumbs, o => o.MapFrom(s => Breadcrumbs(s)))
            .ForMember(d => d.Products, o => o.MapFrom(s => s.Products.Items))
            .ForMember(d => d.TotalCount, o => o.MapFrom(s => s.Products.TotalCount))
            .ForMember(d => d.FirstItem, o => o.MapFrom(s => s.Products.FirstItem))
            .ForMember(d => d.LastItem, o => o.MapFrom(s => s.Products.LastItem))
            .ForMember(d => d.Page, o => o.MapFrom(s => s.Products.Page))
            .ForMember(d => d.TotalPages, o => o.MapFrom(s => s.Products.TotalPages))
            .ForMember(d => d.Query, o => o.MapFrom(s => s.Filter))
            .ForMember(d => d.CategoryTiles, o => o.Ignore())
            .ForMember(d => d.ActiveFilters, o => o.Ignore())
            .ForMember(d => d.SortOptions, o => o.Ignore())
            .ForMember(d => d.Pager, o => o.Ignore())
            .AfterMap((_, d) =>
            {
                KeepSelectedOptions(d);
                d.ActiveFilters = ActiveFilters(d);
                d.SortOptions = SortOptions(ShopSorts, d.Query.Sort);
                d.Pager = PagerViewModel.Create(d.Page, d.TotalPages, n => d.Query.ToUrl(d.BasePath, n), "#results");
            });

        // ---------- Search page ----------
        CreateMap<SearchQueryModel, ProductFilterDto>()
            .ForMember(d => d.ProductIds, o => o.Ignore())
            .ForMember(d => d.Query, o => o.MapFrom(s => s.Q))
            .ForMember(d => d.Sort, o => o.MapFrom(s => SortFromUrl(s.Sort, SearchSorts)))
            .ForMember(d => d.PageSize, o => o.MapFrom(_ => PageSize))
            .ForMember(d => d.ScopeCategorySlug, o => o.Ignore())
            .ForMember(d => d.Categories, o => o.Ignore())
            .ForMember(d => d.Brands, o => o.Ignore())
            .ForMember(d => d.Sizes, o => o.Ignore())
            .ForMember(d => d.Colours, o => o.Ignore())
            .ForMember(d => d.MinPrice, o => o.Ignore())
            .ForMember(d => d.MaxPrice, o => o.Ignore())
            .ForMember(d => d.InStock, o => o.Ignore())
            .ForMember(d => d.OnSaleOnly, o => o.Ignore())
            .ForMember(d => d.NewArrivalsOnly, o => o.Ignore())
            .ForMember(d => d.FeaturedOnly, o => o.Ignore())
            .ForMember(d => d.ExcludeProductId, o => o.Ignore());

        // Step 1: the results.
        CreateMap<PagedResultDto<ProductCardDto>, SearchPageViewModel>()
            .ForMember(d => d.Products, o => o.MapFrom(s => s.Items))
            .ForMember(d => d.Query, o => o.Ignore())
            .ForMember(d => d.Sort, o => o.Ignore())
            .ForMember(d => d.SortOptions, o => o.Ignore())
            .ForMember(d => d.Pager, o => o.Ignore())
            .ForMember(d => d.Categories, o => o.Ignore());

        // Step 2 (mapped onto the same ViewModel): what was searched, the sort menu and the page links.
        CreateMap<SearchQueryModel, SearchPageViewModel>()
            .ForMember(d => d.Query, o => o.MapFrom(s => CleanQuery(s.Q)))
            .ForMember(d => d.Sort, o => o.MapFrom(s => SortToUrl(SortFromUrl(s.Sort, SearchSorts), SearchSorts)))
            .ForMember(d => d.SortOptions, o => o.Ignore())
            .ForMember(d => d.Pager, o => o.Ignore())
            .ForMember(d => d.Products, o => o.Ignore())
            .ForMember(d => d.TotalCount, o => o.Ignore())
            .ForMember(d => d.FirstItem, o => o.Ignore())
            .ForMember(d => d.LastItem, o => o.Ignore())
            .ForMember(d => d.Page, o => o.Ignore())
            .ForMember(d => d.TotalPages, o => o.Ignore())
            .ForMember(d => d.Categories, o => o.Ignore())
            .AfterMap((_, d) =>
            {
                d.SortOptions = SortOptions(SearchSorts, d.Sort);
                d.Pager = PagerViewModel.Create(d.Page, d.TotalPages, n => SearchUrl(d.Query, d.Sort, n));
            });

        CreateMap<CategoryDto, CategoryLinkViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => CategoryUrl(s.Slug)));

        // ---------- Live search JSON ----------
        CreateMap<ProductSuggestionDto, SuggestedProductViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => CatalogViewProfile.ProductUrl(s.Slug)))
            .ForMember(d => d.Category, o => o.MapFrom(s => s.CategoryName))
            .ForMember(d => d.Price, o => o.MapFrom(s => MoneyFormatter.Format(s.Price)))
            .ForMember(d => d.Was, o => o.MapFrom(s => s.CompareAtPrice > s.Price ? MoneyFormatter.Format(s.CompareAtPrice) : null))
            .ForMember(d => d.Image, o => o.MapFrom(s => s.ImageUrl ?? CatalogViewProfile.PlaceholderImage));

        CreateMap<SearchSuggestionsDto, SearchSuggestionsViewModel>()
            .ForMember(d => d.Total, o => o.MapFrom(s => s.TotalProducts))
            .ForMember(d => d.SeeAllUrl, o => o.MapFrom(s => SearchUrl(s.Query, null, 1)));
    }

    // ---------- URL value helpers ----------

    public static string CategoryUrl(string slug) => "/shop/" + slug;

    public static ProductSort SortFromUrl(string? value, (string Value, ProductSort Sort, string Label)[] options)
    {
        foreach (var option in options)
            if (string.Equals(option.Value, value?.Trim(), StringComparison.OrdinalIgnoreCase)) return option.Sort;
        return options[0].Sort;
    }

    public static string SortToUrl(ProductSort sort, (string Value, ProductSort Sort, string Label)[] options)
    {
        foreach (var option in options)
            if (option.Sort == sort) return option.Value;
        return options[0].Value;
    }

    /// <summary>?stock=in → only in stock, ?stock=out → only sold out, both or neither → everything.</summary>
    public static bool? StockFromUrl(IEnumerable<string>? values)
    {
        var list = (values ?? []).Select(v => v.Trim().ToLowerInvariant()).ToList();
        var wantIn = list.Contains("in");
        var wantOut = list.Contains("out");
        return wantIn == wantOut ? null : wantIn;
    }

    public static List<string> StockToUrl(bool? inStock) => inStock switch
    {
        true => ["in"],
        false => ["out"],
        _ => []
    };

    public static string SearchUrl(string? query, string? sort, int page)
    {
        var url = "/search?q=" + Uri.EscapeDataString(query ?? string.Empty);
        if (!string.IsNullOrEmpty(sort) && sort != SearchQueryModel.DefaultSort) url += "&sort=" + Uri.EscapeDataString(sort);
        if (page > 1) url += "&page=" + page;
        return url;
    }

    private static string CleanQuery(string? q)
    {
        var clean = (q ?? string.Empty).Trim();
        return clean.Length > 80 ? clean[..80] : clean;
    }

    // ---------- Page text ----------

    private static string PageDescription(ProductListingDto s) =>
        !string.IsNullOrWhiteSpace(s.ScopeCategory?.Description) ? s.ScopeCategory.Description!
        : s.ScopeCategory is null ? AllProductsDescription
        : $"Our {s.ScopeCategory.Name.ToLowerInvariant()}, chosen for quality and made to last.";

    private static string MetaTitle(ProductListingDto s)
    {
        var title = !string.IsNullOrWhiteSpace(s.ScopeCategory?.MetaTitle) ? s.ScopeCategory.MetaTitle!
            : s.ScopeCategory is null ? "Shop the collection"
            : s.ScopeParentCategory is null ? s.ScopeCategory.Name
            : $"{s.ScopeCategory.Name} · {s.ScopeParentCategory.Name}";
        return s.Products.Page > 1 ? $"{title} (page {s.Products.Page})" : title;
    }

    private static string MetaDescription(ProductListingDto s)
    {
        var text = !string.IsNullOrWhiteSpace(s.ScopeCategory?.MetaDescription) ? s.ScopeCategory.MetaDescription!
            : s.ScopeCategory is null
            ? "Shop Bin Rahat clothing, watches and accessories, chosen for quality and made to last. Cash on delivery across Pakistan."
            : !string.IsNullOrWhiteSpace(s.ScopeCategory.Description)
                ? s.ScopeCategory.Description!
                : $"Shop {s.ScopeCategory.Name.ToLowerInvariant()} at Bin Rahat, chosen for quality and made to last. Cash on delivery across Pakistan.";
        return text.Length > 160 ? text[..157].TrimEnd() + "..." : text;
    }

    private static List<BreadcrumbViewModel> Breadcrumbs(ProductListingDto s)
    {
        var crumbs = new List<BreadcrumbViewModel> { new() { Name = "Home", Url = "/" }, new() { Name = "Shop", Url = "/shop" } };
        if (s.ScopeParentCategory is not null)
            crumbs.Add(new BreadcrumbViewModel { Name = s.ScopeParentCategory.Name, Url = CategoryUrl(s.ScopeParentCategory.Slug) });
        if (s.ScopeCategory is not null)
            crumbs.Add(new BreadcrumbViewModel { Name = s.ScopeCategory.Name, Url = CategoryUrl(s.ScopeCategory.Slug) });
        return crumbs;
    }

    private static List<SortOptionViewModel> SortOptions((string Value, ProductSort Sort, string Label)[] options, string? current) =>
        options.Select(o => new SortOptionViewModel
        {
            Value = o.Value,
            Label = o.Label,
            IsSelected = string.Equals(o.Value, current, StringComparison.OrdinalIgnoreCase)
        }).ToList();

    // ---------- Filters ----------

    /// <summary>
    /// A chosen option can drop out of its facet when other filters leave no product for it.
    /// Keep it listed (count 0) so the form still sends it and it can be unticked.
    /// </summary>
    private static void KeepSelectedOptions(ShopPageViewModel d)
    {
        static void Keep(List<FacetOptionViewModel> options, List<string> selected)
        {
            foreach (var value in selected.Where(v => !options.Any(o => string.Equals(o.Value, v, StringComparison.OrdinalIgnoreCase))))
                options.Add(new FacetOptionViewModel { Value = value, Label = value });
            foreach (var option in options) option.IsSelected = selected.Contains(option.Value, StringComparer.OrdinalIgnoreCase);
        }

        Keep(d.Facets.Categories, d.Query.Category);
        Keep(d.Facets.Brands, d.Query.Brand);
        Keep(d.Facets.Sizes, d.Query.Size);
        Keep(d.Facets.Colours, d.Query.Colour);
    }

    private static List<ActiveFilterViewModel> ActiveFilters(ShopPageViewModel d)
    {
        var chips = new List<ActiveFilterViewModel>();
        void Add(string label, Action<ShopQueryModel> remove)
        {
            var query = d.Query.Copy();
            remove(query);
            chips.Add(new ActiveFilterViewModel { Label = label, RemoveUrl = query.ToUrl(d.BasePath) });
        }
        static string LabelOf(List<FacetOptionViewModel> options, string value) =>
            options.FirstOrDefault(o => string.Equals(o.Value, value, StringComparison.OrdinalIgnoreCase))?.Label ?? value;

        foreach (var value in d.Query.Category) Add(LabelOf(d.Facets.Categories, value), q => q.Category.RemoveAll(v => v == value));
        foreach (var value in d.Query.Brand) Add(LabelOf(d.Facets.Brands, value), q => q.Brand.RemoveAll(v => v == value));
        foreach (var value in d.Query.Size) Add($"Size: {value}", q => q.Size.RemoveAll(v => v == value));
        foreach (var value in d.Query.Colour) Add(LabelOf(d.Facets.Colours, value), q => q.Colour.RemoveAll(v => v == value));

        var (min, max) = (d.Query.Min, d.Query.Max);
        if (min is not null || max is not null)
        {
            var label = min is not null && max is not null ? $"{MoneyFormatter.Format(min)} – {MoneyFormatter.Format(max)}"
                : min is not null ? $"From {MoneyFormatter.Format(min)}"
                : $"Up to {MoneyFormatter.Format(max)}";
            Add(label, q => (q.Min, q.Max) = (null, null));
        }

        if (d.Query.Stock.Contains("in")) Add("In stock", q => q.Stock.Clear());
        if (d.Query.Stock.Contains("out")) Add("Sold out", q => q.Stock.Clear());
        if (d.Query.IsOnSale()) Add("On sale", q => q.Sale = null);
        if (d.Query.IsNew()) Add("New arrivals", q => q.New = null);
        return chips;
    }
}
