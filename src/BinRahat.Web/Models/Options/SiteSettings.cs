namespace BinRahat.Web.Models.Options;

/// <summary>
/// Public address of the store (section "Site"). Used for canonical links, Open Graph, structured data,
/// the sitemap and robots.txt. Empty = use the address of the current request.
/// Set it to the live domain (e.g. https://binrahat.pk) when the site goes live.
/// </summary>
public class SiteSettings
{
    public const string SectionName = "Site";

    public string? BaseUrl { get; set; }

    /// <summary>false keeps search engines out (e.g. on a staging copy): robots.txt disallows everything.</summary>
    public bool AllowIndexing { get; set; } = true;
}
