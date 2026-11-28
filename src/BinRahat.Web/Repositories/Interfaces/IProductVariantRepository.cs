using BinRahat.Web.Models.Entities.Catalog;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="ProductVariant"/>.</summary>
public interface IProductVariantRepository : IGenericRepository<ProductVariant>
{
    /// <summary>An active variant of a published product (null when it cannot be bought).</summary>
    Task<ProductVariant?> GetPurchasableAsync(int variantId, CancellationToken ct = default);
}
