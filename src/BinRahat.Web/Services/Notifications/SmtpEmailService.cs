using System.Text.RegularExpressions;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace BinRahat.Web.Services.Notifications;

/// <summary>
/// Sends email over SMTP (Gmail first; any SMTP server works by changing settings).
/// While "Email:Enabled" is false or no username is set, the email is only logged.
/// </summary>
public partial class SmtpEmailService(IOptionsMonitor<EmailSettings> options, ILogger<SmtpEmailService> logger) : IEmailService
{
    private const string Provider = "Smtp";

    public async Task<NotificationResultDto> SendAsync(EmailMessageDto message, CancellationToken ct = default)
    {
        var settings = options.CurrentValue;
        if (!settings.Enabled || string.IsNullOrWhiteSpace(settings.Username))
        {
            logger.LogInformation("[Email not sent, SMTP not configured] To: {To} | Subject: {Subject}", message.To, message.Subject);
            return NotificationResultDto.Logged(Provider + " (not configured)");
        }

        try
        {
            var mime = new MimeMessage();
            mime.From.Add(new MailboxAddress(settings.FromName, string.IsNullOrWhiteSpace(settings.FromEmail) ? settings.Username : settings.FromEmail));
            mime.To.Add(new MailboxAddress(message.ToName ?? string.Empty, message.To));
            if (!string.IsNullOrWhiteSpace(message.ReplyTo)) mime.ReplyTo.Add(MailboxAddress.Parse(message.ReplyTo));
            mime.Subject = message.Subject;
            mime.Body = new BodyBuilder
            {
                HtmlBody = message.HtmlBody,
                TextBody = message.TextBody ?? HtmlTags().Replace(message.HtmlBody, string.Empty)
            }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(settings.Host, settings.Port,
                settings.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto, ct);
            await client.AuthenticateAsync(settings.Username, settings.Password ?? string.Empty, ct);
            await client.SendAsync(new MailKit.SendRequest(mime), ct);
            await client.DisconnectAsync(true, ct);

            return NotificationResultDto.Sent(Provider);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Email to {To} failed", message.To);
            return NotificationResultDto.Failed(Provider, ex.Message);
        }
    }

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex HtmlTags();
}
