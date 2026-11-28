namespace BinRahat.Web.Models.Options;

/// <summary>
/// SMTP settings (section "Email"). For Gmail use smtp.gmail.com, port 587 and a Google
/// "App password" (never the normal Gmail password). Keep secrets in user-secrets, not appsettings.
/// While <see cref="Enabled"/> is false, emails are only written to the log and NotificationLogs table.
/// </summary>
public class EmailSettings
{
    public const string SectionName = "Email";

    public bool Enabled { get; set; }
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public bool UseStartTls { get; set; } = true;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Bin Rahat";
}
