using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Notification;

/// <summary>A channel-agnostic message: the notification service routes it to email or SMS.</summary>
public class NotificationRequestDto
{
    public NotificationChannel Channel { get; set; }
    /// <summary>Email address or phone number, depending on the channel.</summary>
    public string Recipient { get; set; } = string.Empty;
    public string? RecipientName { get; set; }
    /// <summary>Email subject (ignored for SMS).</summary>
    public string? Subject { get; set; }
    /// <summary>HTML for email, plain text for SMS.</summary>
    public string Body { get; set; } = string.Empty;
}
