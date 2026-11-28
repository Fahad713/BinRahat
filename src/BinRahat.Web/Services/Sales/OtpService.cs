using System.Security.Cryptography;
using System.Text;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Sales;

/// <summary>
/// Six-digit codes by text message. Rules: valid for a few minutes, a limited number of tries,
/// a short wait before a new code, and only a salted hash is saved.
/// </summary>
public class OtpService(
    IOtpCodeRepository codes,
    INotificationService notifications,
    IOptionsMonitor<CheckoutSettings> checkoutOptions,
    IOptionsMonitor<SmsSettings> smsOptions,
    IHostEnvironment environment,
    TimeProvider clock) : IOtpService
{
    private CheckoutSettings Settings => checkoutOptions.CurrentValue;

    public async Task<OtpSendResultDto> SendAsync(string phone, OtpPurpose purpose, string? reference, CancellationToken ct = default)
    {
        var normalized = PhoneNumberHelper.NormalizePakistaniMobile(phone);
        if (normalized is null) return new OtpSendResultDto { Error = "Enter a Pakistani mobile number, e.g. 0300 1234567." };

        var result = new OtpSendResultDto { MaskedPhone = Mask(normalized) };
        var now = clock.GetUtcNow().UtcDateTime;

        var latest = await codes.GetLatestAsync(normalized, purpose, reference, ct);
        if (latest is not null && latest.ConsumedAt is null)
        {
            var wait = (int)Math.Ceiling((latest.CreatedAt.AddSeconds(Settings.OtpResendSeconds) - now).TotalSeconds);
            if (wait > 0)
            {
                result.ResendAfterSeconds = wait;
                result.Error = $"Please wait {wait} seconds before asking for a new code.";
                return result;
            }
        }

        var code = RandomNumberGenerator.GetInt32(0, (int)Math.Pow(10, Settings.OtpLength)).ToString(new string('0', Settings.OtpLength));
        await codes.PostAsync(new OtpCode
        {
            Phone = normalized,
            Purpose = purpose,
            Reference = reference,
            CodeHash = Hash(normalized, reference, code),
            ExpiresAt = now.AddMinutes(Settings.OtpExpiryMinutes)
        }, ct);

        var text = purpose == OtpPurpose.CodOrderVerification
            ? $"Bin Rahat: your code to confirm order {reference} is {code}. It expires in {Settings.OtpExpiryMinutes} minutes."
            : $"Bin Rahat: your verification code is {code}. It expires in {Settings.OtpExpiryMinutes} minutes.";
        var sms = await notifications.SendSmsAsync(new SmsMessageDto { PhoneNumber = normalized, Message = text }, ct);

        result.Sent = sms.Succeeded;
        result.ResendAfterSeconds = Settings.OtpResendSeconds;
        if (!sms.Succeeded) result.Error = "We couldn't send the text message. Please try again in a minute.";

        var smsIsLogOnly = string.Equals(smsOptions.CurrentValue.Provider, "LogOnly", StringComparison.OrdinalIgnoreCase);
        if (environment.IsDevelopment() && Settings.ShowOtpInDevelopment && smsIsLogOnly) result.DevelopmentCode = code;

        return result;
    }

    public async Task<ServiceResult> VerifyAsync(string phone, OtpPurpose purpose, string? reference, string code, CancellationToken ct = default)
    {
        var normalized = PhoneNumberHelper.NormalizePakistaniMobile(phone);
        var entered = new string((code ?? string.Empty).Where(char.IsDigit).ToArray());
        if (normalized is null || entered.Length != Settings.OtpLength)
            return ServiceResult.Failure($"Enter the {Settings.OtpLength}-digit code we sent you.");

        var latest = await codes.GetLatestAsync(normalized, purpose, reference, ct);
        var now = clock.GetUtcNow().UtcDateTime;
        if (latest is null || latest.ConsumedAt is not null) return ServiceResult.Failure("Please ask for a new code.");
        if (latest.ExpiresAt < now) return ServiceResult.Failure("That code has expired. Please ask for a new one.");
        if (latest.Attempts >= Settings.OtpMaxAttempts) return ServiceResult.Failure("Too many wrong tries. Please ask for a new code.");

        var matches = CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Hash(normalized, reference, entered)), Encoding.ASCII.GetBytes(latest.CodeHash));

        if (!matches)
        {
            await codes.PatchAsync(latest.Id, o => o.Attempts++, ct);
            var left = Settings.OtpMaxAttempts - latest.Attempts - 1;
            return ServiceResult.Failure(left > 0
                ? $"That code isn't right. {left} {(left == 1 ? "try" : "tries")} left."
                : "Too many wrong tries. Please ask for a new code.");
        }

        await codes.PatchAsync(latest.Id, o => o.ConsumedAt = now, ct);
        return ServiceResult.Success();
    }

    private static string Hash(string phone, string? reference, string code) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"binrahat-otp|{phone}|{reference}|{code}")));

    /// <summary>923001234567 → 0300 ***4567</summary>
    private static string Mask(string normalized) =>
        normalized.Length == 12 ? $"0{normalized[2..5]} ***{normalized[^4..]}" : normalized;
}
