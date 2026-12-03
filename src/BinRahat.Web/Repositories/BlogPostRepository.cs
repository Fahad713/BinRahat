using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class BlogPostRepository(ApplicationDbContext context) : GenericRepository<BlogPost>(context), IBlogPostRepository
{
    /// <summary>The admin list shows each post's category.</summary>
    protected override IQueryable<BlogPost> ListQuery(bool includeInactive) =>
        Query(includeInactive).Include(p => p.BlogCategory);

    private IQueryable<BlogPost> Published(DateTime nowUtc) =>
        Query().Include(p => p.BlogCategory).Where(p => p.IsPublished && (p.PublishedAt == null || p.PublishedAt <= nowUtc));

    public async Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedPageAsync(
        string? categorySlug, int page, int pageSize, DateTime nowUtc, CancellationToken ct = default)
    {
        var query = Published(nowUtc);
        if (!string.IsNullOrWhiteSpace(categorySlug))
            query = query.Where(p => p.BlogCategory != null && p.BlogCategory.IsActive && p.BlogCategory.Slug == categorySlug);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(p => p.PublishedAt).ThenByDescending(p => p.Id)
            .Skip((Math.Max(1, page) - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public Task<BlogPost?> GetPublishedBySlugAsync(string slug, DateTime nowUtc, CancellationToken ct = default) =>
        Published(nowUtc).FirstOrDefaultAsync(p => p.Slug == slug, ct);

    public async Task<IReadOnlyList<BlogPost>> GetRecentAsync(int take, string? excludeSlug, DateTime nowUtc, CancellationToken ct = default) =>
        await Published(nowUtc)
            .Where(p => excludeSlug == null || p.Slug != excludeSlug)
            .OrderByDescending(p => p.PublishedAt).ThenByDescending(p => p.Id)
            .Take(take)
            .ToListAsync(ct);

    public async Task<Dictionary<int, int>> CountPublishedByCategoryAsync(DateTime nowUtc, CancellationToken ct = default) =>
        await Query()
            .Where(p => p.IsPublished && (p.PublishedAt == null || p.PublishedAt <= nowUtc) && p.BlogCategoryId != null)
            .GroupBy(p => p.BlogCategoryId!.Value)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, ct);
}
