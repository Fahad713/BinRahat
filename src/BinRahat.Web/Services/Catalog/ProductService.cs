using AutoMapper;
using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Catalog;

public class ProductService(
    IProductRepository products,
    ICategoryRepository categories,
    IWishlistService wishlist,
    IMapper mapper) : IProductService
{
    /// <summary>Clothing sizes in this order first; anything else (waist, shoe, ml) follows numerically, then A to Z.</summary>
    private static readonly string[] SizeOrder = ["XXS", "XS", "S", "M", "L", "XL", "XXL", "3XL"];

    public async Task<ProductListingDto> GetListingAsync(ProductFilterDto filter, CancellationToken ct = default)
    {
        Normalize(filter);
        var listing = new ProductListingDto { Filter = filter };

        if (filter.ScopeCategorySlug is not null)
        {
            var scope = await categories.GetBySlugAsync(filter.ScopeCategorySlug, ct);
            if (scope is null) return listing; // Unknown category: ScopeCategory stays null and the controller shows 404.
            listing.ScopeCategory = mapper.Map<CategoryDto>(scope);
            if (scope.ParentCategoryId is int parentId)
            {
                var parent = await categories.GetByIdAsync(parentId, ct: ct);
                if (parent is not null) listing.ScopeParentCategory = mapper.Map<CategoryDto>(parent);
            }
        }

        listing.Products = await GetCardsAsync(filter, ct);
        listing.Facets = await products.GetFacetsAsync(filter, ct);
        listing.Facets.Sizes = SortSizes(listing.Facets.Sizes);
        return listing;
    }

    public async Task<PagedResultDto<ProductCardDto>> GetCardsAsync(ProductFilterDto filter, CancellationToken ct = default)
    {
        Normalize(filter);
        var (items, total) = await products.GetPageAsync(filter, ct);
        var cards = mapper.Map<List<ProductCardDto>>(items);
        await MarkWishlistedAsync(cards, ct);

        return new PagedResultDto<ProductCardDto>
        {
            Items = cards,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = total
        };
    }

    public async Task<ProductDetailDto?> GetDetailAsync(string slug, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(slug)) return null;
        var product = await products.GetBySlugWithDetailsAsync(slug.Trim().ToLowerInvariant(), ct);
        if (product is null) return null;

        var detail = mapper.Map<ProductDetailDto>(product);
        detail.IsWishlisted = (await wishlist.GetProductIdsAsync(ct)).Contains(detail.Id);
        return detail;
    }

    public async Task<IReadOnlyList<ProductCardDto>> GetRelatedAsync(ProductDetailDto product, int take = 4, CancellationToken ct = default)
    {
        var related = (await GetCardsAsync(new ProductFilterDto
        {
            ScopeCategorySlug = product.CategorySlug,
            ExcludeProductId = product.Id,
            PageSize = take
        }, ct)).Items;

        if (related.Count < take && product.ParentCategorySlug is not null)
        {
            var more = await GetCardsAsync(new ProductFilterDto
            {
                ScopeCategorySlug = product.ParentCategorySlug,
                ExcludeProductId = product.Id,
                PageSize = take * 2
            }, ct);
            related.AddRange(more.Items.Where(m => related.All(r => r.Id != m.Id)).Take(take - related.Count));
        }

        return related;
    }

    public async Task<SearchSuggestionsDto> GetSuggestionsAsync(string query, int take = 5, CancellationToken ct = default)
    {
        var q = (query ?? string.Empty).Trim();
        if (q.Length > 80) q = q[..80];
        var result = new SearchSuggestionsDto { Query = q };
        if (q.Length < 2) return result;

        var (items, total) = await products.SearchSuggestionsAsync(q, Math.Clamp(take, 1, 10), ct);
        result.Products = mapper.Map<List<ProductSuggestionDto>>(items);
        result.TotalProducts = total;

        var matchingCategories = await categories.GetAllAsync(c => c.Name.Contains(q), ct: ct);
        result.Categories = mapper.Map<List<CategoryDto>>(matchingCategories.OrderBy(c => c.SortOrder).Take(4));
        return result;
    }

    // ---------- helpers ----------

    private async Task MarkWishlistedAsync(List<ProductCardDto> cards, CancellationToken ct)
    {
        if (cards.Count == 0) return;
        var ids = await wishlist.GetProductIdsAsync(ct);
        if (ids.Count == 0) return;
        foreach (var card in cards) card.IsWishlisted = ids.Contains(card.Id);
    }

    /// <summary>Cleans query-string input so the repository always gets sane values.</summary>
    private static void Normalize(ProductFilterDto f)
    {
        f.Page = Math.Max(1, f.Page);
        f.PageSize = Math.Clamp(f.PageSize, 1, 48);
        f.Query = string.IsNullOrWhiteSpace(f.Query) ? null : f.Query.Trim();
        if (f.Query?.Length > 80) f.Query = f.Query[..80];
        f.ScopeCategorySlug = string.IsNullOrWhiteSpace(f.ScopeCategorySlug) ? null : f.ScopeCategorySlug.Trim().ToLowerInvariant();
        f.Categories = Clean(f.Categories, lower: true);
        f.Brands = Clean(f.Brands, lower: true);
        f.Sizes = Clean(f.Sizes);
        f.Colours = Clean(f.Colours);
        if (f.MinPrice < 0) f.MinPrice = null;
        if (f.MaxPrice <= 0) f.MaxPrice = null;
        if (f is { MinPrice: decimal min, MaxPrice: decimal max } && min > max) (f.MinPrice, f.MaxPrice) = (max, min);
    }

    /// <summary>Accepts repeated values (?size=S&amp;size=M) and comma lists (?size=S,M).</summary>
    private static List<string> Clean(IEnumerable<string>? values, bool lower = false) =>
        (values ?? [])
            .SelectMany(v => (v ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Select(v => lower ? v.ToLowerInvariant() : v)
            .Where(v => v.Length is > 0 and <= 80)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(20)
            .ToList();

    private static List<FacetOptionDto> SortSizes(List<FacetOptionDto> sizes) =>
        sizes
            .OrderBy(s => SizeRank(s.Value))
            .ThenBy(s => LeadingNumber(s.Value))
            .ThenBy(s => s.Value, StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static int SizeRank(string size)
    {
        var index = Array.IndexOf(SizeOrder, size.ToUpperInvariant());
        return index >= 0 ? index : int.MaxValue;
    }

    private static decimal LeadingNumber(string size)
    {
        var digits = new string(size.TakeWhile(c => char.IsDigit(c) || c == '.').ToArray());
        return decimal.TryParse(digits, System.Globalization.CultureInfo.InvariantCulture, out var n) ? n : decimal.MaxValue;
    }
}
