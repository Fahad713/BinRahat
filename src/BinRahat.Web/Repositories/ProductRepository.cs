using BinRahat.Web.Data;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class ProductRepository(ApplicationDbContext context) : GenericRepository<Product>(context), IProductRepository
{
    /// <summary>Option names treated as size and colour by the shop filters.</summary>
    public static readonly string[] SizeOptionNames = ["Size"];
    public static readonly string[] ColourOptionNames = ["Colour", "Color"];

    /// <summary>Which filter group to leave out when counting that group's own options.</summary>
    private enum Facet { None, Category, Brand, Size, Colour, Price, Stock }

    private IQueryable<Product> Published() => Query().Where(p => p.IsPublished && p.Category.IsActive);

    public Task<Product?> GetBySlugWithDetailsAsync(string slug, CancellationToken ct = default) =>
        Published()
            .Where(p => p.Slug == slug)
            .Include(p => p.Category).ThenInclude(c => c.ParentCategory)
            .Include(p => p.Brand)
            .Include(p => p.Images.Where(i => i.IsActive).OrderByDescending(i => i.IsPrimary).ThenBy(i => i.SortOrder))
            .Include(p => p.Options.Where(o => o.IsActive).OrderBy(o => o.SortOrder))
                .ThenInclude(o => o.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder))
            .Include(p => p.Variants.Where(v => v.IsActive))
                .ThenInclude(v => v.OptionValues.Where(ov => ov.IsActive))
            .AsSplitQuery()
            .FirstOrDefaultAsync(ct);

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPageAsync(ProductFilterDto filter, CancellationToken ct = default)
    {
        var query = ApplyFilter(Published(), filter, Facet.None);
        var total = await query.CountAsync(ct);

        var page = Math.Max(1, filter.Page);
        var size = Math.Clamp(filter.PageSize, 1, 60);
        var items = await WithCardData(ApplySort(query, filter))
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<ProductFacetsDto> GetFacetsAsync(ProductFilterDto filter, CancellationToken ct = default)
    {
        var facets = new ProductFacetsDto();
        var scope = await GetScopeAsync(filter.ScopeCategorySlug, ct);

        // Categories: top level on the whole shop, sub-categories inside a top-level category.
        if (scope is null || scope.ParentCategoryId is null)
        {
            var categoryQuery = ApplyFilter(Published(), filter, Facet.Category);
            var counts = scope is null
                ? await categoryQuery.GroupBy(p => p.Category.ParentCategoryId ?? p.CategoryId)
                    .Select(g => new { Id = g.Key, Count = g.Count() }).ToListAsync(ct)
                : await categoryQuery.GroupBy(p => p.CategoryId)
                    .Select(g => new { Id = g.Key, Count = g.Count() }).ToListAsync(ct);

            var parentId = scope?.Id;
            var categories = await Context.Categories.AsNoTracking()
                .Where(c => c.IsActive && c.ParentCategoryId == parentId)
                .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
                .Select(c => new { c.Id, c.Name, c.Slug })
                .ToListAsync(ct);

            facets.Categories = categories
                .Select(c => new FacetOptionDto { Value = c.Slug, Label = c.Name, Count = counts.FirstOrDefault(x => x.Id == c.Id)?.Count ?? 0 })
                .Where(c => c.Count > 0 || filter.Categories.Contains(c.Value))
                .ToList();
        }

        facets.Brands = await ApplyFilter(Published(), filter, Facet.Brand)
            .Where(p => p.BrandId != null && p.Brand!.IsActive)
            .GroupBy(p => new { p.Brand!.Slug, p.Brand.Name })
            .Select(g => new FacetOptionDto { Value = g.Key.Slug, Label = g.Key.Name, Count = g.Count() })
            .OrderBy(f => f.Label)
            .ToListAsync(ct);

        facets.Sizes = await OptionFacetAsync(ApplyFilter(Published(), filter, Facet.Size), SizeOptionNames, ct);
        facets.Colours = await OptionFacetAsync(ApplyFilter(Published(), filter, Facet.Colour), ColourOptionNames, ct);

        var priceQuery = ApplyFilter(Published(), filter, Facet.Price);
        if (await priceQuery.AnyAsync(ct))
        {
            facets.PriceMin = await priceQuery.MinAsync(p => p.Price, ct);
            facets.PriceMax = await priceQuery.MaxAsync(p => p.Price, ct);
        }

        var stockQuery = ApplyFilter(Published(), filter, Facet.Stock);
        facets.InStockCount = await stockQuery.CountAsync(p => p.Variants.Any(v => v.IsActive && v.StockQuantity > 0), ct);
        facets.OutOfStockCount = await stockQuery.CountAsync(p => !p.Variants.Any(v => v.IsActive && v.StockQuantity > 0), ct);

        return facets;
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> SearchSuggestionsAsync(string query, int take, CancellationToken ct = default)
    {
        var filter = new ProductFilterDto { Query = query, Sort = ProductSort.Relevance };
        var matches = ApplyFilter(Published(), filter, Facet.None);
        var total = await matches.CountAsync(ct);
        var items = await WithCardData(ApplySort(matches, filter)).Take(take).ToListAsync(ct);
        return (items, total);
    }

    public async Task UpdateRatingAsync(int productId, CancellationToken ct = default)
    {
        var product = await Set.FirstOrDefaultAsync(p => p.Id == productId, ct);
        if (product is null) return;

        var ratings = await Context.Reviews.AsNoTracking()
            .Where(r => r.ProductId == productId && r.IsActive && r.IsApproved)
            .Select(r => r.Rating)
            .ToListAsync(ct);

        product.ReviewCount = ratings.Count;
        product.AverageRating = ratings.Count == 0 ? 0 : Math.Round((decimal)ratings.Average(), 2);
        await Context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<(string Slug, DateTime LastModified)>> GetSitemapAsync(CancellationToken ct = default) =>
        (await Published().OrderBy(p => p.Id).Select(p => new { p.Slug, Changed = p.UpdatedAt ?? p.CreatedAt }).ToListAsync(ct))
            .Select(p => (p.Slug, p.Changed)).ToList();

    // ---------- Admin ----------
    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetAdminPageAsync(ProductAdminQueryDto q, CancellationToken ct = default)
    {
        var query = Query(includeInactive: true);
        query = q.Filter switch
        {
            ProductAdminFilter.Published => query.Where(p => p.IsActive && p.IsPublished),
            ProductAdminFilter.Drafts => query.Where(p => p.IsActive && !p.IsPublished),
            ProductAdminFilter.LowStock => query.Where(p => p.IsActive && p.Variants.Any(v => v.IsActive && v.StockQuantity > 0 && v.StockQuantity <= v.LowStockThreshold)),
            ProductAdminFilter.SoldOut => query.Where(p => p.IsActive && !p.Variants.Any(v => v.IsActive && v.StockQuantity > 0)),
            ProductAdminFilter.Deactivated => query.Where(p => !p.IsActive),
            _ => query.Where(p => p.IsActive)
        };
        if (q.CategoryId is int categoryId)
            query = query.Where(p => p.CategoryId == categoryId || p.Category.ParentCategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var term = q.Search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Sku.Contains(term) || p.Variants.Any(v => v.Sku.Contains(term)));
        }

        var total = await query.CountAsync(ct);
        var size = Math.Clamp(q.PageSize, 1, 100);
        var items = await query
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images.Where(i => i.IsActive).OrderByDescending(i => i.IsPrimary).ThenBy(i => i.SortOrder).Take(1))
            .Include(p => p.Variants.Where(v => v.IsActive))
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            .Skip((Math.Max(1, q.Page) - 1) * size)
            .Take(size)
            .AsSplitQuery()
            .ToListAsync(ct);
        return (items, total);
    }

    public Task<Product?> GetForAdminAsync(int id, CancellationToken ct = default) =>
        Query(includeInactive: true)
            .Where(p => p.Id == id)
            .Include(p => p.Category)
            .Include(p => p.Images.Where(i => i.IsActive).OrderBy(i => i.SortOrder).ThenBy(i => i.Id))
            .Include(p => p.Options.Where(o => o.IsActive).OrderBy(o => o.SortOrder))
                .ThenInclude(o => o.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder))
            .Include(p => p.Variants.OrderByDescending(v => v.IsActive).ThenBy(v => v.Id))
            .AsSplitQuery()
            .FirstOrDefaultAsync(ct);

    public Task<Product?> GetTrackedForEditAsync(int id, CancellationToken ct = default) =>
        Set.Where(p => p.Id == id)
            .Include(p => p.Images)
            .Include(p => p.Options).ThenInclude(o => o.Values)
            .Include(p => p.Variants).ThenInclude(v => v.OptionValues)
            .AsSplitQuery()
            .FirstOrDefaultAsync(ct);

    public Task SaveAsync(CancellationToken ct = default) => Context.SaveChangesAsync(ct);

    public Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken ct = default) =>
        Query(includeInactive: true).AnyAsync(p => p.Slug == slug && (excludeId == null || p.Id != excludeId), ct);

    public Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken ct = default) =>
        Query(includeInactive: true).AnyAsync(p => p.Sku == sku && (excludeId == null || p.Id != excludeId), ct);

    public async Task<HashSet<string>> GetVariantSkusInUseAsync(IEnumerable<string> skus, IEnumerable<int> excludeVariantIds, CancellationToken ct = default)
    {
        var list = skus.ToList();
        var exclude = excludeVariantIds.ToList();
        var used = await Context.ProductVariants.AsNoTracking()
            .Where(v => list.Contains(v.Sku) && !exclude.Contains(v.Id))
            .Select(v => v.Sku)
            .ToListAsync(ct);
        return used.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public async Task<HashSet<string>> GetVariantSkusStartingWithAsync(string prefix, CancellationToken ct = default) =>
        (await Context.ProductVariants.AsNoTracking().Where(v => v.Sku.StartsWith(prefix)).Select(v => v.Sku).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    // ---------- Query building ----------

    private Task<Category?> GetScopeAsync(string? slug, CancellationToken ct) =>
        string.IsNullOrWhiteSpace(slug)
            ? Task.FromResult<Category?>(null)
            : Context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.IsActive && c.Slug == slug, ct);

    private static IQueryable<Product> ApplyFilter(IQueryable<Product> query, ProductFilterDto f, Facet skip)
    {
        if (f.ProductIds.Count > 0)
        {
            var ids = f.ProductIds;
            query = query.Where(p => ids.Contains(p.Id));
        }

        if (!string.IsNullOrWhiteSpace(f.ScopeCategorySlug))
        {
            var scope = f.ScopeCategorySlug;
            query = query.Where(p => p.Category.Slug == scope || (p.Category.ParentCategory != null && p.Category.ParentCategory.Slug == scope));
        }

        if (!string.IsNullOrWhiteSpace(f.Query))
        {
            foreach (var word in f.Query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Take(6))
            {
                var w = word;
                query = query.Where(p =>
                    p.Name.Contains(w) ||
                    (p.ShortDescription != null && p.ShortDescription.Contains(w)) ||
                    p.Sku.Contains(w) ||
                    p.Category.Name.Contains(w) ||
                    (p.Category.ParentCategory != null && p.Category.ParentCategory.Name.Contains(w)) ||
                    (p.Brand != null && p.Brand.Name.Contains(w)));
            }
        }

        if (f.ExcludeProductId is int exclude) query = query.Where(p => p.Id != exclude);
        if (f.OnSaleOnly) query = query.Where(p => p.CompareAtPrice != null && p.CompareAtPrice > p.Price);
        if (f.NewArrivalsOnly) query = query.Where(p => p.IsNewArrival);
        if (f.FeaturedOnly) query = query.Where(p => p.IsFeatured);

        if (skip != Facet.Category && f.Categories.Count > 0)
        {
            var slugs = f.Categories;
            query = query.Where(p => slugs.Contains(p.Category.Slug) || (p.Category.ParentCategory != null && slugs.Contains(p.Category.ParentCategory.Slug)));
        }

        if (skip != Facet.Brand && f.Brands.Count > 0)
        {
            var brands = f.Brands;
            query = query.Where(p => p.Brand != null && brands.Contains(p.Brand.Slug));
        }

        if (skip != Facet.Size && f.Sizes.Count > 0) query = WithOptionValue(query, SizeOptionNames, f.Sizes);
        if (skip != Facet.Colour && f.Colours.Count > 0) query = WithOptionValue(query, ColourOptionNames, f.Colours);

        if (skip != Facet.Price)
        {
            if (f.MinPrice is decimal min) query = query.Where(p => p.Price >= min);
            if (f.MaxPrice is decimal max) query = query.Where(p => p.Price <= max);
        }

        if (skip != Facet.Stock && f.InStock is bool inStock)
        {
            query = inStock
                ? query.Where(p => p.Variants.Any(v => v.IsActive && v.StockQuantity > 0))
                : query.Where(p => !p.Variants.Any(v => v.IsActive && v.StockQuantity > 0));
        }

        return query;
    }

    private static IQueryable<Product> WithOptionValue(IQueryable<Product> query, string[] optionNames, List<string> values) =>
        query.Where(p => p.Options.Any(o => o.IsActive && optionNames.Contains(o.Name) &&
                                            o.Values.Any(v => v.IsActive && values.Contains(v.Value))));

    private static IQueryable<Product> ApplySort(IQueryable<Product> query, ProductFilterDto f) => f.Sort switch
    {
        ProductSort.Newest => query.OrderByDescending(p => p.IsNewArrival).ThenByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id),
        ProductSort.PriceLowToHigh => query.OrderBy(p => p.Price).ThenBy(p => p.Name),
        ProductSort.PriceHighToLow => query.OrderByDescending(p => p.Price).ThenBy(p => p.Name),
        ProductSort.TopRated => query.OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.ReviewCount).ThenBy(p => p.Name),
        ProductSort.NameAToZ => query.OrderBy(p => p.Name),
        ProductSort.Relevance when !string.IsNullOrWhiteSpace(f.Query) =>
            query.OrderByDescending(p => p.Name.StartsWith(f.Query!))
                 .ThenByDescending(p => p.Name.Contains(f.Query!))
                 .ThenByDescending(p => p.IsFeatured)
                 .ThenBy(p => p.Name),
        _ => query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
    };

    /// <summary>Loads only what a product card shows.</summary>
    private static IQueryable<Product> WithCardData(IQueryable<Product> query) =>
        query
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images.Where(i => i.IsActive).OrderByDescending(i => i.IsPrimary).ThenBy(i => i.SortOrder).Take(2))
            .Include(p => p.Options.Where(o => o.IsActive && ColourOptionNames.Contains(o.Name)))
                .ThenInclude(o => o.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder))
            .Include(p => p.Variants.Where(v => v.IsActive))
            .AsSplitQuery();

    private static async Task<List<FacetOptionDto>> OptionFacetAsync(IQueryable<Product> products, string[] optionNames, CancellationToken ct)
    {
        var rows = await products
            .SelectMany(p => p.Options
                .Where(o => o.IsActive && optionNames.Contains(o.Name))
                .SelectMany(o => o.Values.Where(v => v.IsActive))
                .Select(v => new { ProductId = p.Id, v.Value, v.ColorHex }))
            .ToListAsync(ct);

        return rows
            .GroupBy(r => r.Value, StringComparer.OrdinalIgnoreCase)
            .Select(g => new FacetOptionDto
            {
                Value = g.Key,
                Label = g.Key,
                Count = g.Select(r => r.ProductId).Distinct().Count(),
                Hex = g.Select(r => r.ColorHex).FirstOrDefault(h => h != null)
            })
            .ToList();
    }
}
