using BinRahat.Web.Models.Entities.Content;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="BlogPost"/>.</summary>
public interface IBlogPostRepository : IGenericRepository<BlogPost>
{
    /// <summary>Published posts (publish date reached), newest first, optionally in one category.</summary>
    Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedPageAsync(string? categorySlug, int page, int pageSize, DateTime nowUtc, CancellationToken ct = default);

    Task<BlogPost?> GetPublishedBySlugAsync(string slug, DateTime nowUtc, CancellationToken ct = default);

    /// <summary>Other recent posts, for "keep reading".</summary>
    Task<IReadOnlyList<BlogPost>> GetRecentAsync(int take, string? excludeSlug, DateTime nowUtc, CancellationToken ct = default);

    /// <summary>Published post count per category id.</summary>
    Task<Dictionary<int, int>> CountPublishedByCategoryAsync(DateTime nowUtc, CancellationToken ct = default);
}
