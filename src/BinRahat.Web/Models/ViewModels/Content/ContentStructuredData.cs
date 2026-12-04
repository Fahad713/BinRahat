using System.Text.Json;
using System.Text.Json.Serialization;

namespace BinRahat.Web.Models.ViewModels.Content;

/// <summary>
/// schema.org JSON-LD for journal posts, the FAQ and breadcrumbs. System.Text.Json escapes &lt; and &gt;,
/// so the output is safe inside a &lt;script&gt; tag. URLs are made absolute with the site address.
/// </summary>
public static class ContentStructuredData
{
    private static readonly JsonSerializerOptions Json = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    public static string Article(JournalPostViewModel post, Func<string?, string> absolute, string storeName) =>
        JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "BlogPosting",
            ["headline"] = post.Title,
            ["description"] = post.MetaDescription,
            ["image"] = post.CoverImageUrl is null ? null : absolute(post.CoverImageUrl),
            ["datePublished"] = post.DateIso,
            ["dateModified"] = post.UpdatedIso,
            ["mainEntityOfPage"] = absolute(post.Url),
            ["author"] = new Dictionary<string, object> { ["@type"] = post.AuthorName is null ? "Organization" : "Person", ["name"] = post.AuthorName ?? storeName },
            ["publisher"] = new Dictionary<string, object>
            {
                ["@type"] = "Organization",
                ["name"] = storeName,
                ["logo"] = new Dictionary<string, object> { ["@type"] = "ImageObject", ["url"] = absolute("/images/brand/logo-full.png") }
            }
        }, Json);

    public static string Faq(FaqPageViewModel faq) =>
        JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "FAQPage",
            ["mainEntity"] = faq.Groups.SelectMany(g => g.Items).Select(i => new Dictionary<string, object>
            {
                ["@type"] = "Question",
                ["name"] = i.Question,
                ["acceptedAnswer"] = new Dictionary<string, object> { ["@type"] = "Answer", ["text"] = i.AnswerText }
            }).ToList()
        }, Json);

    /// <summary>Home → … → current page.</summary>
    public static string Breadcrumbs(Func<string?, string> absolute, params (string Name, string Url)[] trail) =>
        JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "BreadcrumbList",
            ["itemListElement"] = trail.Select((t, i) => new Dictionary<string, object>
            {
                ["@type"] = "ListItem",
                ["position"] = i + 1,
                ["name"] = t.Name,
                ["item"] = absolute(t.Url)
            }).ToList()
        }, Json);
}
