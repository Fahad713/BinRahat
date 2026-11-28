using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.Entities.Settings;

/// <summary>Every email and SMS the store sends (or only logs while a provider is not set up).</summary>
public class NotificationLog : BaseEntity
{
    public NotificationChannel Channel { get; set; }
    public string Recipient { get; set; } = string.Empty;
    public string? Subject { get; set; }
    public string Body { get; set; } = string.Empty;
    public NotificationStatus Status { get; set; }
    public string? Provider { get; set; }
    public string? Error { get; set; }
}
