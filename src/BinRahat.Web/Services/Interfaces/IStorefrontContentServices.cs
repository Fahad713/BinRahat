using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Content;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Pages, FAQ and the journal on the storefront (cached for a few minutes; admin changes clear the cache).</summary>
public interface IStorefrontContentService
{
    Task<ContentPageDto?> GetPageAsync(string slug, CancellationToken ct = default);
    /// <summary>Policy pages (shipping, returns, privacy, terms), for the footer and policy pages.</summary>
    Task<IReadOnlyList<ContentPageLinkDto>> GetPolicyLinksAsync(CancellationToken ct = default);
    Task<IReadOnlyList<FaqGroupDto>> GetFaqAsync(CancellationToken ct = default);

    Task<PagedResultDto<BlogPostSummaryDto>> GetJournalAsync(string? categorySlug, int page, int pageSize, CancellationToken ct = default);
    Task<BlogPostDto?> GetPostAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<BlogPostSummaryDto>> GetRecentPostsAsync(int take, string? excludeSlug = null, CancellationToken ct = default);
    /// <summary>Categories that have published posts.</summary>
    Task<IReadOnlyList<BlogCategoryLinkDto>> GetJournalCategoriesAsync(CancellationToken ct = default);

    /// <summary>Clears the cached pages and FAQ (called after admin edits).</summary>
    void ClearCache();
}

/// <summary>The contact form: saves the message for the admin inbox and emails the store.</summary>
public interface IContactService
{
    Task<ServiceResult> SendAsync(ContactMessageDto dto, CancellationToken ct = default);

    // ---------- Admin inbox ----------
    Task<PagedResultDto<ContactMessageAdminDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default);
    Task<ContactMessageAdminDto?> OpenAsync(int id, CancellationToken ct = default);
    Task<int> CountUnreadAsync(CancellationToken ct = default);
    Task<ServiceResult> SetActiveAsync(int id, bool isActive, CancellationToken ct = default);
}

/// <summary>sitemap.xml and robots.txt.</summary>
public interface ISitemapService
{
    Task<IReadOnlyList<SitemapEntryDto>> GetEntriesAsync(CancellationToken ct = default);
}
