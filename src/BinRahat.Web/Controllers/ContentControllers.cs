using System.Text;
using System.Xml;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.ViewModels.Content;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>About, the policy and other admin pages, the FAQ and the contact form.</summary>
public class PagesController(
    IStorefrontContentService content,
    IContactService contact,
    IStoreSettingService storeSettings,
    IMapper mapper) : Controller
{
    [HttpGet("about")]
    public Task<IActionResult> About(CancellationToken ct) => PageAsync("about", ct);

    [HttpGet("pages/{slug}")]
    public async Task<IActionResult> Page(string slug, CancellationToken ct) =>
        string.Equals(slug, "about", StringComparison.OrdinalIgnoreCase) ? RedirectPermanent("/about") : await PageAsync(slug, ct);

    [HttpGet("faq")]
    public async Task<IActionResult> Faq(CancellationToken ct) =>
        View(new FaqPageViewModel { Groups = mapper.Map<List<FaqGroupViewModel>>(await content.GetFaqAsync(ct)) });

    [HttpGet("contact")]
    public async Task<IActionResult> Contact(bool sent, CancellationToken ct)
    {
        var model = mapper.Map<ContactPageViewModel>(await storeSettings.GetStoreInfoAsync(ct));
        model.Sent = sent;
        return View(model);
    }

    [HttpPost("contact")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact([Bind(Prefix = "Form")] ContactFormViewModel form, CancellationToken ct)
    {
        // Bots fill in the hidden field: pretend it worked and drop the message.
        if (!string.IsNullOrEmpty(form.Website)) return Redirect("/contact?sent=true");

        if (ModelState.IsValid)
        {
            var result = await contact.SendAsync(mapper.Map<ContactMessageDto>(form), ct);
            if (result.Succeeded) return Redirect("/contact?sent=true");
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
        }

        var model = mapper.Map<ContactPageViewModel>(await storeSettings.GetStoreInfoAsync(ct));
        model.Form = form;
        return View(model);
    }

    private async Task<IActionResult> PageAsync(string slug, CancellationToken ct)
    {
        var page = await content.GetPageAsync(slug, ct);
        if (page is null) return NotFound();

        var model = mapper.Map<ContentPageViewModel>(page);
        if (model.IsPolicy)
        {
            model.OtherPolicies = mapper.Map<List<PageLinkViewModel>>(await content.GetPolicyLinksAsync(ct));
            model.OtherPolicies.ForEach(p => p.IsCurrent = p.Url == model.Url);
        }
        return View("Page", model);
    }
}

/// <summary>The journal (blog): all posts, a category, and one post.</summary>
public class JournalController(IStorefrontContentService content, IMapper mapper) : Controller
{
    public const int PageSize = 9;

    [HttpGet("blog")]
    public IActionResult Blog() => RedirectPermanent("/journal");

    [HttpGet("blog/{slug}")]
    public IActionResult BlogPost(string slug) => RedirectPermanent("/journal/" + slug);

    [HttpGet("journal")]
    public Task<IActionResult> Index(int page = 1, CancellationToken ct = default) => ListAsync(null, page, ct);

    [HttpGet("journal/category/{slug}")]
    public Task<IActionResult> Category(string slug, int page = 1, CancellationToken ct = default) => ListAsync(slug, page, ct);

    [HttpGet("journal/{slug}")]
    public async Task<IActionResult> Post(string slug, CancellationToken ct)
    {
        var post = await content.GetPostAsync(slug, ct);
        if (post is null) return NotFound();

        var model = mapper.Map<JournalPostViewModel>(post);
        model.MorePosts = mapper.Map<List<JournalCardViewModel>>(await content.GetRecentPostsAsync(3, post.Slug, ct));
        return View(model);
    }

    private async Task<IActionResult> ListAsync(string? categorySlug, int page, CancellationToken ct)
    {
        var categories = mapper.Map<List<JournalCategoryLinkViewModel>>(await content.GetJournalCategoriesAsync(ct));
        var current = categorySlug is null ? null : categories.FirstOrDefault(c => c.Url.EndsWith("/" + categorySlug, StringComparison.OrdinalIgnoreCase));
        if (categorySlug is not null && current is null) return NotFound();

        var posts = await content.GetJournalAsync(categorySlug, page, PageSize, ct);
        if (page > 1 && posts.Items.Count == 0) return NotFound();

        var model = mapper.Map<JournalIndexViewModel>(posts);
        var baseUrl = current?.Url ?? "/journal";
        if (current is not null) current.IsOn = true;
        model.Categories = categories;
        model.CategoryName = current?.Name;
        model.Url = page > 1 ? $"{baseUrl}?page={page}" : baseUrl;
        model.Pager = PagerViewModel.Create(posts.Page, posts.TotalPages, p => p == 1 ? baseUrl : $"{baseUrl}?page={p}");
        return View("Index", model);
    }
}

/// <summary>sitemap.xml and robots.txt for search engines.</summary>
public class SeoController(ISitemapService sitemap, ISiteUrlService site) : Controller
{
    [HttpGet("sitemap.xml")]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> Sitemap(CancellationToken ct)
    {
        var entries = await sitemap.GetEntriesAsync(ct);
        var output = new StringBuilder();
        using (var xml = XmlWriter.Create(output, new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 }))
        {
            xml.WriteStartDocument();
            xml.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");
            foreach (var entry in entries)
            {
                xml.WriteStartElement("url");
                xml.WriteElementString("loc", site.Absolute(entry.Path));
                if (entry.LastModified is DateTime changed) xml.WriteElementString("lastmod", changed.ToString("yyyy-MM-dd"));
                xml.WriteElementString("changefreq", entry.ChangeFrequency);
                xml.WriteElementString("priority", entry.Priority.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
                xml.WriteEndElement();
            }
            xml.WriteEndElement();
        }
        return Content(output.ToString().Replace("encoding=\"utf-16\"", "encoding=\"utf-8\""), "application/xml", Encoding.UTF8);
    }

    [HttpGet("robots.txt")]
    [ResponseCache(Duration = 3600)]
    public IActionResult Robots()
    {
        var text = site.AllowIndexing
            ? $"""
              User-agent: *
              Disallow: /admin
              Disallow: /account
              Disallow: /cart
              Disallow: /checkout
              Disallow: /order/
              Disallow: /payments/
              Disallow: /search
              Disallow: /style-guide

              Sitemap: {site.Absolute("/sitemap.xml")}
              """
            : "User-agent: *\nDisallow: /\n";
        return Content(text, "text/plain", Encoding.UTF8);
    }
}
