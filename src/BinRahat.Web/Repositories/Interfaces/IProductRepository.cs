using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.Entities.Catalog;

namespace BinRahat.Web.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    /// <summary>A published product with its images, options and variants (for the product page).</summary>
    Task<Product?> GetBySlugWithDetailsAsync(string slug, CancellationToken ct = default);

    /// <summary>
    /// One page of published products matching the filter, with what a product card needs
    /// (category, brand, first two photos, colour values and variants for stock).
    /// </summary>
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPageAsync(ProductFilterDto filter, CancellationToken ct = default);

    /// <summary>Filter options with counts, built from the products in scope.</summary>
    Task<ProductFacetsDto> GetFacetsAsync(ProductFilterDto filter, CancellationToken ct = default);

    /// <summary>Up to <paramref name="take"/> published products whose name, category or brand matches.</summary>
    Task<(IReadOnlyList<Product> Items, int TotalCount)> SearchSuggestionsAsync(string query, int take, CancellationToken ct = default);

    /// <summary>Recalculates AverageRating and ReviewCount from the approved reviews.</summary>
    Task UpdateRatingAsync(int productId, CancellationToken ct = default);

    /// <summary>Every published product's link and last change, for sitemap.xml.</summary>
    Task<IReadOnlyList<(string Slug, DateTime LastModified)>> GetSitemapAsync(CancellationToken ct = default);

    // ---------- Admin ----------
    /// <summary>Admin list (deactivated products too, by filter), newest first, with category, brand, main photo and variants.</summary>
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetAdminPageAsync(ProductAdminQueryDto query, CancellationToken ct = default);

    /// <summary>A product for the editor (read only): category, active photos, options and every variant.</summary>
    Task<Product?> GetForAdminAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// A tracked product with all its options, values, variants, variant links and photos (deactivated ones too),
    /// for the service to change and then <see cref="SaveAsync"/>.
    /// </summary>
    Task<Product?> GetTrackedForEditAsync(int id, CancellationToken ct = default);

    /// <summary>Saves the changes made to a product loaded with <see cref="GetTrackedForEditAsync"/>.</summary>
    Task SaveAsync(CancellationToken ct = default);

    Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken ct = default);
    Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken ct = default);

    /// <summary>Which of these variant SKUs are already used by variants other than <paramref name="excludeVariantIds"/>.</summary>
    Task<HashSet<string>> GetVariantSkusInUseAsync(IEnumerable<string> skus, IEnumerable<int> excludeVariantIds, CancellationToken ct = default);

    /// <summary>Every variant SKU that starts with this prefix (to pick new unique ones).</summary>
    Task<HashSet<string>> GetVariantSkusStartingWithAsync(string prefix, CancellationToken ct = default);
}
