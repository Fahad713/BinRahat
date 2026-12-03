using BinRahat.Web.Models.Entities.Catalog;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="ProductVariant"/>.</summary>
public interface IProductVariantRepository : IGenericRepository<ProductVariant>
{
    /// <summary>An active variant of a published product (null when it cannot be bought).</summary>
    Task<ProductVariant?> GetPurchasableAsync(int variantId, CancellationToken ct = default);

    /// <summary>Active variants of active products at or below their low-stock alert (sold out included), lowest first.</summary>
    Task<IReadOnlyList<ProductVariant>> GetLowStockAsync(int take, CancellationToken ct = default);

    /// <summary>How many active variants are low (1 up to the alert) and how many are sold out.</summary>
    Task<(int Low, int SoldOut)> CountStockAlertsAsync(CancellationToken ct = default);
}
