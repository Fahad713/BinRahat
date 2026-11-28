using AutoMapper;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Notifications;

public class NotificationService(
    IEmailService emailService,
    IEnumerable<ISmsSender> smsSenders,
    IOptionsMonitor<SmsSettings> smsOptions,
    INotificationLogRepository logRepository,
    IMapper mapper,
    ILogger<NotificationService> logger) : INotificationService
{
    public Task<NotificationResultDto> SendAsync(NotificationRequestDto request, CancellationToken ct = default) =>
        request.Channel switch
        {
            NotificationChannel.Email => SendEmailAsync(mapper.Map<EmailMessageDto>(request), ct),
            NotificationChannel.Sms => SendSmsAsync(mapper.Map<SmsMessageDto>(request), ct),
            _ => throw new ArgumentOutOfRangeException(nameof(request), request.Channel, "Unknown channel.")
        };

    public async Task<NotificationResultDto> SendEmailAsync(EmailMessageDto message, CancellationToken ct = default)
    {
        var result = await emailService.SendAsync(message, ct);
        await WriteLogAsync(mapper.Map<NotificationLog>(message), result, ct);
        return result;
    }

    public async Task<NotificationResultDto> SendSmsAsync(SmsMessageDto message, CancellationToken ct = default)
    {
        var phone = PhoneNumberHelper.NormalizePakistaniMobile(message.PhoneNumber);
        NotificationResultDto result;

        if (phone is null)
        {
            result = NotificationResultDto.Failed("-", "Not a valid Pakistani mobile number.");
        }
        else
        {
            var providerName = smsOptions.CurrentValue.Provider;
            var sender = smsSenders.FirstOrDefault(s => string.Equals(s.ProviderName, providerName, StringComparison.OrdinalIgnoreCase))
                         ?? smsSenders.First(s => s.ProviderName == "LogOnly");
            message.PhoneNumber = phone;
            result = await sender.SendAsync(phone, message.Message, ct);
        }

        await WriteLogAsync(mapper.Map<NotificationLog>(message), result, ct);
        return result;
    }

    private async Task WriteLogAsync(NotificationLog log, NotificationResultDto result, CancellationToken ct)
    {
        try
        {
            mapper.Map(result, log);
            await logRepository.PostAsync(log, ct);
        }
        catch (Exception ex)
        {
            // Logging must never break the customer's action.
            logger.LogError(ex, "Could not save notification log");
        }
    }
}
