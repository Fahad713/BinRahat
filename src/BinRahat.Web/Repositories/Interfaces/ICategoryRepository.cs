using BinRahat.Web.Models.Entities.Catalog;

namespace BinRahat.Web.Repositories.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    /// <summary>Top-level menu categories with their active, menu-visible sub-categories, in sort order.</summary>
    Task<IReadOnlyList<Category>> GetMenuTreeAsync(CancellationToken ct = default);

    Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default);

    Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken ct = default);

    /// <summary>How many active products each category holds (category id → count).</summary>
    Task<Dictionary<int, int>> GetProductCountsAsync(CancellationToken ct = default);
}
