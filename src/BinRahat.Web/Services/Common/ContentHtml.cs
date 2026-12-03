using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace BinRahat.Web.Services.Common;

/// <summary>
/// Turns page, FAQ and journal text typed in the admin into safe HTML. Plain text becomes paragraphs
/// (a blank line starts a new one); simple HTML is kept, but scripts, styles, frames, event handlers and
/// javascript: links are removed.
/// </summary>
public static partial class ContentHtml
{
    public static string Render(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var trimmed = text.Trim();
        return LooksLikeHtml(trimmed) ? Sanitize(trimmed) : Paragraphs(trimmed);
    }

    /// <summary>Plain-text excerpt (tags removed), cut at a word boundary.</summary>
    public static string PlainText(string? text, int maxLength = 160)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var plain = WebUtility.HtmlDecode(Tags().Replace(text, " "));
        plain = Spaces().Replace(plain, " ").Trim();
        if (plain.Length <= maxLength) return plain;
        var cut = plain.LastIndexOf(' ', maxLength);
        return plain[..(cut > 40 ? cut : maxLength)].TrimEnd(',', '.', ';', ':') + "…";
    }

    /// <summary>Minutes to read at about 220 words a minute (at least 1).</summary>
    public static int ReadingMinutes(string? text) =>
        Math.Max(1, (int)Math.Round(PlainText(text, int.MaxValue).Split(' ', StringSplitOptions.RemoveEmptyEntries).Length / 220.0));

    private static bool LooksLikeHtml(string text) => KnownTag().IsMatch(text);

    private static string Paragraphs(string text)
    {
        var html = new StringBuilder();
        foreach (var block in BlankLines().Split(text))
        {
            var lines = block.Split('\n').Select(l => WebUtility.HtmlEncode(l.TrimEnd('\r')));
            html.Append("<p>").Append(string.Join("<br>", lines)).Append("</p>");
        }
        return html.ToString();
    }

    private static string Sanitize(string html)
    {
        html = Dangerous().Replace(html, string.Empty);
        html = DangerousOpen().Replace(html, string.Empty);
        html = EventHandlers().Replace(html, string.Empty);
        html = ScriptLinks().Replace(html, "$1=\"#\"");
        return html;
    }

    [GeneratedRegex(@"<\s*/?\s*(p|br|h[1-6]|ul|ol|li|a|b|strong|i|em|blockquote|img|figure|figcaption|hr|table|tr|td|th|span|div)\b", RegexOptions.IgnoreCase)]
    private static partial Regex KnownTag();

    [GeneratedRegex(@"<\s*(script|style|iframe|object|embed|form|input|button|textarea|select|link|meta|base)\b[\s\S]*?<\s*/\s*\1\s*>", RegexOptions.IgnoreCase)]
    private static partial Regex Dangerous();

    [GeneratedRegex(@"<\s*/?\s*(script|style|iframe|object|embed|form|input|button|textarea|select|link|meta|base)\b[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex DangerousOpen();

    [GeneratedRegex(@"\s+on[a-z]+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", RegexOptions.IgnoreCase)]
    private static partial Regex EventHandlers();

    [GeneratedRegex(@"\b(href|src)\s*=\s*[""']?\s*(javascript|vbscript|data):[^""'\s>]*[""']?", RegexOptions.IgnoreCase)]
    private static partial Regex ScriptLinks();

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex Tags();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();

    [GeneratedRegex(@"\r?\n\s*\r?\n")]
    private static partial Regex BlankLines();
}
