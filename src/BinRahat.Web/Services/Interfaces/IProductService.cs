using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Product;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Storefront product reads: shop listing with filters, product page, related products and search.</summary>
public interface IProductService
{
    /// <summary>Shop / category / search page: one page of products plus filter options with counts.</summary>
    Task<ProductListingDto> GetListingAsync(ProductFilterDto filter, CancellationToken ct = default);

    /// <summary>Product cards only, without filter counts (homepage tabs, small lists).</summary>
    Task<PagedResultDto<ProductCardDto>> GetCardsAsync(ProductFilterDto filter, CancellationToken ct = default);

    /// <summary>A published product by its link, or null.</summary>
    Task<ProductDetailDto?> GetDetailAsync(string slug, CancellationToken ct = default);

    /// <summary>Products from the same category (then its parent category) to show under a product.</summary>
    Task<IReadOnlyList<ProductCardDto>> GetRelatedAsync(ProductDetailDto product, int take = 4, CancellationToken ct = default);

    /// <summary>Live search drop-down: a few products and matching categories.</summary>
    Task<SearchSuggestionsDto> GetSuggestionsAsync(string query, int take = 5, CancellationToken ct = default);
}
