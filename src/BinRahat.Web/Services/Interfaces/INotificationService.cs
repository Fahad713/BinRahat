using BinRahat.Web.Models.DTOs.Notification;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// One entry point for every customer message. Routes to email or SMS, and writes
/// each attempt to the NotificationLogs table.
/// </summary>
public interface INotificationService
{
    Task<NotificationResultDto> SendAsync(NotificationRequestDto request, CancellationToken ct = default);
    Task<NotificationResultDto> SendSmsAsync(SmsMessageDto message, CancellationToken ct = default);
    Task<NotificationResultDto> SendEmailAsync(EmailMessageDto message, CancellationToken ct = default);
}
