namespace BinRahat.Web.Services.Interfaces;

/// <summary>Absolute links to the store, built from Site:BaseUrl (or the current request when it is empty).</summary>
public interface ISiteUrlService
{
    /// <summary>"https://binrahat.pk" (no trailing slash).</summary>
    string Origin { get; }

    /// <summary>A path or URL made absolute: "/shop" → "https://binrahat.pk/shop".</summary>
    string Absolute(string? pathOrUrl);

    bool AllowIndexing { get; }
}
