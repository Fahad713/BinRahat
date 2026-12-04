using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class CategoryRepository(ApplicationDbContext context) : GenericRepository<Category>(context), ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetMenuTreeAsync(CancellationToken ct = default) =>
        await Query()
            .Where(c => c.ParentCategoryId == null && c.ShowInMenu)
            .Include(c => c.SubCategories.Where(s => s.IsActive && s.ShowInMenu).OrderBy(s => s.SortOrder))
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .AsSplitQuery()
            .ToListAsync(ct);

    public Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        Query().FirstOrDefaultAsync(c => c.Slug == slug, ct);

    public Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken ct = default) =>
        Query(includeInactive: true).AnyAsync(c => c.Slug == slug && (excludeId == null || c.Id != excludeId), ct);

    public async Task<Dictionary<int, int>> GetProductCountsAsync(CancellationToken ct = default) =>
        await Context.Products.AsNoTracking()
            .Where(p => p.IsActive)
            .GroupBy(p => p.CategoryId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, ct);
}
