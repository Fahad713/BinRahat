using System.Globalization;

namespace BinRahat.Web.Services.Common;

/// <summary>Prices are PKR only and shown as "Rs 42,900".</summary>
public static class MoneyFormatter
{
    public static string Format(decimal amount) =>
        "Rs " + Math.Round(amount, 0, MidpointRounding.AwayFromZero).ToString("#,0", CultureInfo.InvariantCulture);

    public static string? Format(decimal? amount) => amount is decimal value ? Format(value) : null;

    /// <summary>Whole-number saving, e.g. 12 for Rs 42,900 instead of Rs 48,500. 0 when not on sale.</summary>
    public static int DiscountPercent(decimal price, decimal? compareAtPrice) =>
        compareAtPrice is decimal was && was > price && was > 0
            ? (int)Math.Round((was - price) / was * 100, MidpointRounding.AwayFromZero)
            : 0;
}
