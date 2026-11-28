using BinRahat.Web.Models.Entities.Catalog;

namespace BinRahat.Web.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    /// <summary>A published product with its images, options and variants (for the product page).</summary>
    Task<Product?> GetBySlugWithDetailsAsync(string slug, CancellationToken ct = default);
}
