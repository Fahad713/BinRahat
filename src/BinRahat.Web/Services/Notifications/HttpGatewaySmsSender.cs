using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Notifications;

/// <summary>
/// Works with most Pakistani SMS gateways that offer a simple HTTP API: the URL template in
/// "Sms:ApiUrl" gets {apiKey}, {sender}, {to} and {message} filled in. If the chosen gateway
/// needs something special (JSON body, OAuth), add a dedicated ISmsSender instead.
/// </summary>
public class HttpGatewaySmsSender(
    HttpClient httpClient,
    IOptionsMonitor<SmsSettings> options,
    ILogger<HttpGatewaySmsSender> logger) : ISmsSender
{
    public string ProviderName => "HttpGateway";

    public async Task<NotificationResultDto> SendAsync(string normalizedPhone, string message, CancellationToken ct = default)
    {
        var settings = options.CurrentValue;
        if (string.IsNullOrWhiteSpace(settings.ApiUrl))
            return NotificationResultDto.Failed(ProviderName, "Sms:ApiUrl is not configured.");

        var url = settings.ApiUrl
            .Replace("{apiKey}", Uri.EscapeDataString(settings.ApiKey ?? string.Empty))
            .Replace("{sender}", Uri.EscapeDataString(settings.SenderId ?? string.Empty))
            .Replace("{to}", Uri.EscapeDataString(normalizedPhone))
            .Replace("{message}", Uri.EscapeDataString(message));

        try
        {
            using var request = new HttpRequestMessage(
                string.Equals(settings.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) ? HttpMethod.Post : HttpMethod.Get, url);
            using var response = await httpClient.SendAsync(request, ct);

            if (response.IsSuccessStatusCode) return NotificationResultDto.Sent(ProviderName);

            var body = await response.Content.ReadAsStringAsync(ct);
            logger.LogError("SMS gateway returned {Status}: {Body}", (int)response.StatusCode, body);
            return NotificationResultDto.Failed(ProviderName, $"Gateway returned {(int)response.StatusCode}.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "SMS to {Phone} failed", normalizedPhone);
            return NotificationResultDto.Failed(ProviderName, ex.Message);
        }
    }
}
