using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BinRahat.Web.Services.Seo;

/// <summary>Every public page for sitemap.xml: the main pages, categories, products, content pages and journal posts.</summary>
public class SitemapService(
    ICategoryService categories,
    IProductRepository products,
    IContentPageRepository pages,
    IBlogPostRepository posts,
    IMemoryCache cache,
    TimeProvider clock) : ISitemapService
{
    /// <summary>Pages with their own address instead of /pages/{slug}.</summary>
    public static readonly Dictionary<string, string> PageRoutes = new(StringComparer.OrdinalIgnoreCase) { ["about"] = "/about" };

    public async Task<IReadOnlyList<SitemapEntryDto>> GetEntriesAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue("sitemap", out List<SitemapEntryDto>? cached) && cached is not null) return cached;

        var entries = new List<SitemapEntryDto>
        {
            new("/", null, "daily", 1.0m),
            new("/shop", null, "daily", 0.9m),
            new("/journal", null, "weekly", 0.6m),
            new("/about", null, "monthly", 0.5m),
            new("/faq", null, "monthly", 0.5m),
            new("/contact", null, "yearly", 0.4m),
            new("/track-order", null, "yearly", 0.3m)
        };

        entries.AddRange((await categories.GetAllAsync(ct: ct)).Where(c => c.ShowInMenu)
            .Select(c => new SitemapEntryDto("/shop/" + c.Slug, c.UpdatedAt ?? c.CreatedAt, "weekly", c.ParentCategoryId is null ? 0.8m : 0.7m)));
        entries.AddRange((await products.GetSitemapAsync(ct))
            .Select(p => new SitemapEntryDto("/products/" + p.Slug, p.LastModified, "weekly", 0.8m)));
        entries.AddRange((await pages.GetAllAsync(ct: ct)).Where(p => !PageRoutes.ContainsKey(p.Slug))
            .Select(p => new SitemapEntryDto("/pages/" + p.Slug, p.UpdatedAt ?? p.CreatedAt, "yearly", p.PageType == ContentPageType.Policy ? 0.3m : 0.5m)));
        entries.AddRange((await posts.GetRecentAsync(500, null, clock.GetUtcNow().UtcDateTime, ct))
            .Select(p => new SitemapEntryDto("/journal/" + p.Slug, p.UpdatedAt ?? p.PublishedAt ?? p.CreatedAt, "monthly", 0.6m)));

        cache.Set("sitemap", entries, TimeSpan.FromMinutes(30));
        return entries;
    }
}
