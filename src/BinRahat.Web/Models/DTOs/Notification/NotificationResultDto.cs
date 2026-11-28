using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Notification;

public class NotificationResultDto
{
    public NotificationStatus Status { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string? Error { get; set; }

    /// <summary>True when sent, or logged because no provider is configured yet (development).</summary>
    public bool Succeeded => Status is NotificationStatus.Sent or NotificationStatus.Logged;

    public static NotificationResultDto Sent(string provider) => new() { Status = NotificationStatus.Sent, Provider = provider };
    public static NotificationResultDto Logged(string provider) => new() { Status = NotificationStatus.Logged, Provider = provider };
    public static NotificationResultDto Failed(string provider, string error) =>
        new() { Status = NotificationStatus.Failed, Provider = provider, Error = error };
}
