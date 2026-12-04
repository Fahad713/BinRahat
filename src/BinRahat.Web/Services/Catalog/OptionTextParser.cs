using System.Text.RegularExpressions;

namespace BinRahat.Web.Services.Catalog;

/// <summary>
/// Reads the short text the admin types for options and attribute values:
/// <c>Size: S, M, L, XL</c> (one option per line) and <c>Black #1C1A18, Tan #B38F55</c> (a value with an optional swatch colour).
/// </summary>
public static partial class OptionTextParser
{
    public const int MaxOptions = 3;
    public const int MaxValuesPerOption = 30;

    public sealed record ParsedValue(string Value, string? ColorHex);
    public sealed record ParsedOption(string Name, List<ParsedValue> Values);

    /// <summary>Values separated by commas or new lines. Duplicates (ignoring case) are dropped.</summary>
    public static List<ParsedValue> ParseValues(string? text)
    {
        var values = new List<ParsedValue>();
        if (string.IsNullOrWhiteSpace(text)) return values;

        foreach (var raw in text.Split([',', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var match = HexAtEnd().Match(raw);
            var value = (match.Success ? raw[..match.Index] : raw).Trim();
            var hex = match.Success ? match.Groups[1].Value.ToUpperInvariant() : null;
            if (value.Length == 0 || value.Length > 80) continue;
            if (values.Any(v => v.Value.Equals(value, StringComparison.OrdinalIgnoreCase))) continue;
            values.Add(new ParsedValue(value, hex is null ? null : "#" + hex));
            if (values.Count == MaxValuesPerOption) break;
        }
        return values;
    }

    /// <summary>One option per line, "Name: value, value". Returns the problems found (empty when fine).</summary>
    public static (List<ParsedOption> Options, List<string> Errors) ParseOptions(string? text)
    {
        var options = new List<ParsedOption>();
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(text)) return (options, errors);

        var lineNumber = 0;
        foreach (var line in text.Split('\n').Select(l => l.Trim()))
        {
            lineNumber++;
            if (line.Length == 0) continue;

            var colon = line.IndexOf(':');
            if (colon <= 0)
            {
                errors.Add($"Line {lineNumber}: write it as \"Name: value, value\", e.g. \"Size: S, M, L\".");
                continue;
            }

            var name = line[..colon].Trim();
            var values = ParseValues(line[(colon + 1)..]);
            if (name.Length > 60) errors.Add($"Line {lineNumber}: keep the option name under 60 characters.");
            else if (values.Count == 0) errors.Add($"Line {lineNumber}: add at least one value for {name}.");
            else if (options.Any(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) errors.Add($"{name} is listed twice.");
            else options.Add(new ParsedOption(name, values));
        }

        if (options.Count > MaxOptions) errors.Add($"Use at most {MaxOptions} options (e.g. Colour, Size and Fit).");
        return (options, errors);
    }

    public static string FormatValues(IEnumerable<ParsedValue> values) =>
        string.Join(", ", values.Select(v => v.ColorHex is null ? v.Value : $"{v.Value} {v.ColorHex}"));

    public static string FormatOptions(IEnumerable<ParsedOption> options) =>
        string.Join("\n", options.Select(o => $"{o.Name}: {FormatValues(o.Values)}"));

    [GeneratedRegex(@"\s*#([0-9A-Fa-f]{6}|[0-9A-Fa-f]{3})$")]
    private static partial Regex HexAtEnd();
}
