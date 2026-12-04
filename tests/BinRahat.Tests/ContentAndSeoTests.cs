using BinRahat.Web.Data.Seed;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.DTOs.Settings;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Content;
using BinRahat.Web.Services.Interfaces;
using BinRahat.Web.Services.Media;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using SkiaSharp;

namespace BinRahat.Tests;

/// <summary>Phase 6: safe page text, starter content, journal, contact form and image optimising.</summary>
public class ContentAndSeoTests
{
    [Fact]
    public void Page_text_becomes_safe_html()
    {
        Assert.Equal("<p>Hello &amp; welcome</p><p>Line one<br>Line two</p>", ContentHtml.Render("Hello & welcome\n\nLine one\nLine two"));

        var html = ContentHtml.Render("<p onclick=\"steal()\">Hi</p><script>alert(1)</script><a href=\"javascript:alert(1)\">x</a><iframe src=\"//evil\"></iframe>");
        Assert.DoesNotContain("script", html);
        Assert.DoesNotContain("onclick", html);
        Assert.DoesNotContain("javascript:", html);
        Assert.DoesNotContain("iframe", html);
        Assert.Contains("<p>Hi</p>", html);

        Assert.Equal("Short text", ContentHtml.PlainText("<p>Short <b>text</b></p>"));
        Assert.EndsWith("…", ContentHtml.PlainText(string.Join(" ", Enumerable.Repeat("word", 100)), 50));
    }

    [Fact]
    public async Task Starter_content_fills_empty_tables_once_and_never_overwrites()
    {
        var db = TestHelpers.CreateContext();
        await StarterContentSeeder.SeedAsync(db, NullLogger.Instance);
        await StarterContentSeeder.SeedAsync(db, NullLogger.Instance);

        Assert.Equal(["about", "privacy", "returns", "shipping", "terms"], db.ContentPages.Select(p => p.Slug).OrderBy(s => s).ToList());
        Assert.Equal(10, db.FaqItems.Count());
        Assert.Equal(3, db.BlogPosts.Count(p => p.IsPublished));

        // The store's own edits are kept on the next start.
        var about = db.ContentPages.Single(p => p.Slug == "about");
        about.Content = "Our own words";
        await db.SaveChangesAsync();
        await StarterContentSeeder.SeedAsync(db, NullLogger.Instance);
        Assert.Equal("Our own words", db.ContentPages.AsNoTracking().Single(p => p.Slug == "about").Content);
    }

    [Fact]
    public async Task Journal_shows_published_posts_by_category_and_hides_drafts()
    {
        var db = TestHelpers.CreateContext();
        await StarterContentSeeder.SeedAsync(db, NullLogger.Instance);
        db.BlogPosts.Add(new() { Title = "Draft", Slug = "draft", Content = "x", IsPublished = false });
        db.BlogPosts.Add(new() { Title = "Later", Slug = "later", Content = "x", IsPublished = true, PublishedAt = DateTime.UtcNow.AddDays(3) });
        await db.SaveChangesAsync();

        var service = new StorefrontContentService(new ContentPageRepository(db), new FaqItemRepository(db), new BlogPostRepository(db),
            new BlogCategoryRepository(db), new MemoryCache(new MemoryCacheOptions()), TestHelpers.CreateMapper(), TimeProvider.System);

        var all = await service.GetJournalAsync(null, 1, 9);
        Assert.Equal(3, all.TotalCount);
        Assert.Equal("choosing-your-first-automatic-watch", all.Items[0].Slug); // newest first
        Assert.Null(await service.GetPostAsync("draft"));
        Assert.Null(await service.GetPostAsync("later"));

        var care = await service.GetJournalAsync("care-guides", 1, 9);
        Assert.Equal("how-to-care-for-a-leather-wallet", Assert.Single(care.Items).Slug);

        var faq = await service.GetFaqAsync();
        Assert.Equal("Orders and delivery", faq[0].Name);
        Assert.Equal(4, (await service.GetPolicyLinksAsync()).Count);
    }

    [Fact]
    public async Task Contact_form_checks_the_message_and_saves_it()
    {
        var db = TestHelpers.CreateContext();
        var service = new ContactService(new ContactMessageRepository(db), new NoNotifications(), new FixedStore(), TestHelpers.CreateMapper(),
            NullLogger<ContactService>.Instance);

        var bad = await service.SendAsync(new ContactMessageDto { Name = "", Email = "nope", Message = "hi" });
        Assert.Equal(3, bad.Errors.Count);

        var ok = await service.SendAsync(new ContactMessageDto { Name = " Sana ", Email = "sana@example.com", Message = "Is the shawl available in grey?" });
        Assert.True(ok.Succeeded);
        var saved = db.ContactMessages.Single();
        Assert.Equal(("Sana", false), (saved.Name, saved.IsRead));
        Assert.Equal(1, await service.CountUnreadAsync());
    }

    [Fact]
    public void Large_photos_are_shrunk_and_saved_as_webp()
    {
        using var bitmap = new SKBitmap(3200, 2400);
        using (var canvas = new SKCanvas(bitmap)) canvas.Clear(new SKColor(179, 143, 85));
        using var jpeg = SKImage.FromBitmap(bitmap).Encode(SKEncodedImageFormat.Jpeg, 90);

        var webp = LocalMediaService.Optimise(jpeg.ToArray());

        Assert.NotNull(webp);
        Assert.Equal(".webp", LocalMediaService.DetectExtension(webp));
        using var result = SKBitmap.Decode(webp);
        Assert.Equal((2000, 1500), (result.Width, result.Height));
        Assert.Null(LocalMediaService.Optimise("not an image"u8.ToArray()));
    }

    private sealed class NoNotifications : INotificationService
    {
        public Task<NotificationResultDto> SendAsync(NotificationRequestDto request, CancellationToken ct = default) => Task.FromResult(NotificationResultDto.Logged("test"));
        public Task<NotificationResultDto> SendSmsAsync(SmsMessageDto message, CancellationToken ct = default) => Task.FromResult(NotificationResultDto.Logged("test"));
        public Task<NotificationResultDto> SendEmailAsync(EmailMessageDto message, CancellationToken ct = default) => Task.FromResult(NotificationResultDto.Logged("test"));
    }

    private sealed class FixedStore : IStoreSettingService
    {
        public Task<StoreInfoDto> GetStoreInfoAsync(CancellationToken ct = default) => Task.FromResult(new StoreInfoDto { ContactEmail = "hello@binrahat.pk" });
        public Task SetValueAsync(string key, string? value, CancellationToken ct = default) => Task.CompletedTask;
        public Task<ServiceResult> SaveStoreSettingsAsync(StoreSettingsEditDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult> SaveAnnouncementAsync(string? text, CancellationToken ct = default) => throw new NotSupportedException();
    }
}
