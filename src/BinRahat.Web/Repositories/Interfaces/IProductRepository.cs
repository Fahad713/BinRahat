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
}
