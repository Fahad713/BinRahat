namespace BinRahat.Web.Services.Common;

/// <summary>Pakistani mobile numbers: accepts 03XXXXXXXXX, +923XXXXXXXXX, 923XXXXXXXXX or 3XXXXXXXXX.</summary>
public static class PhoneNumberHelper
{
    /// <summary>Returns the number as 923XXXXXXXXX, or null when it is not a valid Pakistani mobile number.</summary>
    public static string? NormalizePakistaniMobile(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;

        var digits = new string(input.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("0092")) digits = digits[2..];
        else if (digits.StartsWith('0')) digits = "92" + digits[1..];
        else if (digits.Length == 10 && digits.StartsWith('3')) digits = "92" + digits;

        return digits.Length == 12 && digits.StartsWith("923") ? digits : null;
    }

    /// <summary>Formats 923001234567 as 0300 1234567 for display.</summary>
    public static string ToLocalDisplay(string normalized) =>
        normalized.Length == 12 ? $"0{normalized[2..5]} {normalized[5..]}" : normalized;
}
