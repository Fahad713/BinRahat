using BinRahat.Web.Models.DTOs.Notification;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Sends any email (order confirmations, password resets, newsletters...).</summary>
public interface IEmailService
{
    Task<NotificationResultDto> SendAsync(EmailMessageDto message, CancellationToken ct = default);
}
