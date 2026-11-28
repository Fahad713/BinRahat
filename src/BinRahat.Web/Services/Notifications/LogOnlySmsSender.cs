using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Notifications;

/// <summary>Development SMS sender: writes the message to the console log instead of sending it.</summary>
public class LogOnlySmsSender(ILogger<LogOnlySmsSender> logger) : ISmsSender
{
    public string ProviderName => "LogOnly";

    public Task<NotificationResultDto> SendAsync(string normalizedPhone, string message, CancellationToken ct = default)
    {
        logger.LogWarning("[SMS not sent, development mode] To: {Phone} | {Message}", normalizedPhone, message);
        return Task.FromResult(NotificationResultDto.Logged(ProviderName));
    }
}
