using System.Globalization;

namespace BinRahat.Web.Services.Common;

/// <summary>Dates are stored in UTC and shown in Pakistan time (UTC+5, no daylight saving).</summary>
public static class DateDisplay
{
    public static readonly TimeSpan PakistanOffset = TimeSpan.FromHours(5);

    public static DateTime ToPakistan(DateTime utc)
    {
        var asUtc = utc.Kind == DateTimeKind.Local ? utc.ToUniversalTime() : DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        return DateTime.SpecifyKind(asUtc + PakistanOffset, DateTimeKind.Unspecified);
    }

    /// <summary>A time typed in Pakistan time (e.g. a datetime-local field) as UTC.</summary>
    public static DateTime FromPakistan(DateTime local) =>
        DateTime.SpecifyKind(DateTime.SpecifyKind(local, DateTimeKind.Unspecified) - PakistanOffset, DateTimeKind.Utc);

    /// <summary>"3 Dec 2026".</summary>
    public static string Date(DateTime utc) => ToPakistan(utc).ToString("d MMM yyyy", CultureInfo.InvariantCulture);

    public static string? Date(DateTime? utc) => utc is DateTime value ? Date(value) : null;

    /// <summary>"3 Dec 2026, 4:05 pm".</summary>
    public static string DateTimeText(DateTime utc)
    {
        var local = ToPakistan(utc);
        return local.ToString("d MMM yyyy, h:mm", CultureInfo.InvariantCulture) + (local.Hour < 12 ? " am" : " pm");
    }

    public static string? DateTimeText(DateTime? utc) => utc is DateTime value ? DateTimeText(value) : null;

    /// <summary>"Added 3 Dec 2026 by x · Changed 4 Dec 2026 by y" for the foot of admin forms.</summary>
    public static string Audit(DateTime createdAt, string? createdBy, DateTime? updatedAt, string? updatedBy)
    {
        var text = $"Added {DateTimeText(createdAt)}" + (string.IsNullOrWhiteSpace(createdBy) ? "" : $" by {createdBy}");
        if (updatedAt is DateTime changed)
            text += $" · Last changed {DateTimeText(changed)}" + (string.IsNullOrWhiteSpace(updatedBy) ? "" : $" by {updatedBy}");
        return text;
    }
}
