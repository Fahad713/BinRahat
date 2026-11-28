using BinRahat.Web.Models.DTOs.Notification;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// One SMS provider. Switching providers means adding a class that implements this
/// and choosing it with the "Sms:Provider" setting.
/// </summary>
public interface ISmsSender
{
    /// <summary>The value of "Sms:Provider" that selects this sender.</summary>
    string ProviderName { get; }

    /// <param name="normalizedPhone">Number in 92XXXXXXXXXX format.</param>
    Task<NotificationResultDto> SendAsync(string normalizedPhone, string message, CancellationToken ct = default);
}
