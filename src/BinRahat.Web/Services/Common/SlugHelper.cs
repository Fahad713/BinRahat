using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BinRahat.Web.Services.Common;

/// <summary>Turns names into URL-friendly slugs: "Men's Kurtas &amp; Shawls" → "mens-kurtas-shawls".</summary>
public static partial class SlugHelper
{
    public static string Generate(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var normalized = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) builder.Append(c);
        }

        var slug = builder.ToString().Replace("'", string.Empty);
        slug = NonAlphanumeric().Replace(slug, "-");
        return slug.Trim('-');
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumeric();
}
