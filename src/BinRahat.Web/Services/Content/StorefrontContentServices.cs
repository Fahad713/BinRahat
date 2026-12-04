using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BinRahat.Web.Services.Content;

/// <inheritdoc cref="IStorefrontContentService"/>
public class StorefrontContentService(
    IContentPageRepository pages,
    IFaqItemRepository faqs,
    IBlogPostRepository posts,
    IBlogCategoryRepository blogCategories,
    IMemoryCache cache,
    IMapper mapper,
    TimeProvider clock) : IStorefrontContentService
{
    private static readonly TimeSpan CacheFor = TimeSpan.FromMinutes(10);
    private const string Prefix = "content:";
    /// <summary>Bumped by <see cref="ClearCache"/> so every cached entry is skipped at once.</summary>
    private static int _generation;

    private DateTime Now => clock.GetUtcNow().UtcDateTime;
    private static string Key(string name) => $"{Prefix}{_generation}:{name}";

    public Task<ContentPageDto?> GetPageAsync(string slug, CancellationToken ct = default) =>
        CachedAsync("page:" + slug, async () =>
        {
            var page = await pages.GetBySlugAsync(slug.ToLowerInvariant(), ct);
            return page is null ? null : mapper.Map<ContentPageDto>(page);
        });

    public async Task<IReadOnlyList<ContentPageLinkDto>> GetPolicyLinksAsync(CancellationToken ct = default) =>
        await CachedAsync("policies", async () =>
            mapper.Map<List<ContentPageLinkDto>>((await pages.GetAllAsync(p => p.PageType == ContentPageType.Policy, ct: ct)).OrderBy(p => p.Title))) ?? [];

    public async Task<IReadOnlyList<FaqGroupDto>> GetFaqAsync(CancellationToken ct = default) =>
        await CachedAsync("faq", async () =>
        {
            var items = (await faqs.GetAllAsync(ct: ct)).OrderBy(f => f.SortOrder).ThenBy(f => f.Id).ToList();
            // Groups keep the order of their first question.
            return items.GroupBy(f => f.GroupName)
                .Select(g => new FaqGroupDto { Name = g.Key, Items = mapper.Map<List<FaqEntryDto>>(g) })
                .ToList();
        }) ?? [];

    public async Task<PagedResultDto<BlogPostSummaryDto>> GetJournalAsync(string? categorySlug, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        var (items, total) = await posts.GetPublishedPageAsync(categorySlug, page, pageSize, Now, ct);
        return new PagedResultDto<BlogPostSummaryDto>
        {
            Items = mapper.Map<List<BlogPostSummaryDto>>(items),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<BlogPostDto?> GetPostAsync(string slug, CancellationToken ct = default)
    {
        var post = await posts.GetPublishedBySlugAsync(slug.ToLowerInvariant(), Now, ct);
        return post is null ? null : mapper.Map<BlogPostDto>(post);
    }

    public async Task<IReadOnlyList<BlogPostSummaryDto>> GetRecentPostsAsync(int take, string? excludeSlug = null, CancellationToken ct = default) =>
        mapper.Map<List<BlogPostSummaryDto>>(await posts.GetRecentAsync(take, excludeSlug, Now, ct));

    public async Task<IReadOnlyList<BlogCategoryLinkDto>> GetJournalCategoriesAsync(CancellationToken ct = default)
    {
        var counts = await posts.CountPublishedByCategoryAsync(Now, ct);
        var ids = counts.Keys.ToList();
        var categories = (await blogCategories.GetAllAsync(c => ids.Contains(c.Id), ct: ct)).OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToList();
        var links = mapper.Map<List<BlogCategoryLinkDto>>(categories);
        foreach (var (link, category) in links.Zip(categories)) link.PostCount = counts.GetValueOrDefault(category.Id);
        return links;
    }

    public void ClearCache() => Interlocked.Increment(ref _generation);

    private async Task<T?> CachedAsync<T>(string name, Func<Task<T?>> load) where T : class
    {
        var key = Key(name);
        if (cache.TryGetValue(key, out T? cached)) return cached;
        var value = await load();
        cache.Set(key, value, CacheFor);
        return value;
    }
}

/// <inheritdoc cref="IContactService"/>
public class ContactService(
    IContactMessageRepository messages,
    INotificationService notifications,
    IStoreSettingService storeSettings,
    IMapper mapper,
    ILogger<ContactService> logger) : IContactService
{
    public async Task<ServiceResult> SendAsync(ContactMessageDto dto, CancellationToken ct = default)
    {
        dto.Name = dto.Name?.Trim() ?? string.Empty;
        dto.Email = dto.Email?.Trim() ?? string.Empty;
        dto.Message = dto.Message?.Trim() ?? string.Empty;
        dto.Subject = string.IsNullOrWhiteSpace(dto.Subject) ? null : dto.Subject.Trim();
        dto.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();

        var errors = new List<string>();
        if (dto.Name.Length == 0) errors.Add("Enter your name.");
        if (!MailAddress.TryCreate(dto.Email, out _)) errors.Add("Enter a valid email address so we can reply.");
        if (dto.Message.Length < 10) errors.Add("Write a little more so we can help.");
        if (errors.Count > 0) return ServiceResult.Failure(errors.ToArray());

        await messages.PostAsync(mapper.Map<ContactMessage>(dto), ct);

        // Let the store know (only logged while email is in test mode).
        var store = await storeSettings.GetStoreInfoAsync(ct);
        if (!string.IsNullOrWhiteSpace(store.ContactEmail))
        {
            static string H(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);
            await notifications.SendEmailAsync(new EmailMessageDto
            {
                To = store.ContactEmail,
                Subject = $"New message from {dto.Name}" + (dto.Subject is null ? "" : $": {dto.Subject}"),
                ReplyTo = dto.Email,
                HtmlBody = $"<p><b>{H(dto.Name)}</b> ({H(dto.Email)}{(dto.Phone is null ? "" : ", " + H(dto.Phone))}) wrote:</p><p style=\"white-space:pre-line\">{H(dto.Message)}</p><p>Reply to this email to answer, or see it in the admin under Messages.</p>"
            }, ct);
        }
        logger.LogInformation("Contact message received");
        return ServiceResult.Success();
    }

    public async Task<PagedResultDto<ContactMessageAdminDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default)
    {
        var filters = new List<Expression<Func<ContactMessage, bool>>>();
        if (query.Status == ListStatusFilter.Active) filters.Add(m => m.IsActive);
        if (query.Status == ListStatusFilter.Inactive) filters.Add(m => !m.IsActive);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            filters.Add(m => m.Name.Contains(term) || m.Email.Contains(term) || m.Message.Contains(term) || (m.Subject != null && m.Subject.Contains(term)));
        }

        var page = Math.Max(1, query.Page);
        var (items, total) = await messages.GetPageAsync(page, query.PageSize, filters, q => q.OrderByDescending(m => m.CreatedAt), includeInactive: true, ct);
        return new PagedResultDto<ContactMessageAdminDto> { Items = mapper.Map<List<ContactMessageAdminDto>>(items), Page = page, PageSize = query.PageSize, TotalCount = total };
    }

    public async Task<ContactMessageAdminDto?> OpenAsync(int id, CancellationToken ct = default)
    {
        var message = await messages.PatchAsync(id, m => m.IsRead = true, ct);
        return message is null ? null : mapper.Map<ContactMessageAdminDto>(message);
    }

    public Task<int> CountUnreadAsync(CancellationToken ct = default) => messages.CountAsync(m => !m.IsRead, ct: ct);

    public async Task<ServiceResult> SetActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var done = isActive ? await messages.RestoreAsync(id, ct) : await messages.DeleteAsync(id, ct);
        return done ? ServiceResult.Success() : ServiceResult.Failure("Message not found.");
    }
}
