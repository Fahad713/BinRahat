using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Seo;

/// <inheritdoc cref="ISiteUrlService"/>
public class SiteUrlService(IOptionsMonitor<SiteSettings> options, IHttpContextAccessor http) : ISiteUrlService
{
    public string Origin
    {
        get
        {
            var configured = options.CurrentValue.BaseUrl?.Trim().TrimEnd('/');
            if (!string.IsNullOrEmpty(configured)) return configured;
            var request = http.HttpContext?.Request;
            return request is null ? "http://localhost" : $"{request.Scheme}://{request.Host}";
        }
    }

    public string Absolute(string? pathOrUrl)
    {
        if (string.IsNullOrEmpty(pathOrUrl)) return Origin + "/";
        if (pathOrUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || pathOrUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return pathOrUrl;
        return Origin + (pathOrUrl.StartsWith('/') ? pathOrUrl : "/" + pathOrUrl);
    }

    public bool AllowIndexing => options.CurrentValue.AllowIndexing;
}
