using System.Globalization;
using System.Net.Mail;
using BinRahat.Web.Data.Configuration;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Settings;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.DataProtection;

namespace BinRahat.Web.Services.Settings;

/// <inheritdoc cref="IIntegrationSettingsService"/>
public class IntegrationSettingsService(
    IStoreSettingRepository repository,
    StoreConfigurationProvider storeConfiguration,
    IConfiguration configuration,
    IDataProtectionProvider dataProtection,
    ILogger<IntegrationSettingsService> logger) : IIntegrationSettingsService
{
    public const string Group = "Integration";
    private IDataProtector Protector => dataProtection.CreateProtector("BinRahat.IntegrationSettings.v1");

    private sealed record Field(string Key, string Label, string Group, IntegrationFieldKind Kind, string? Help = null, string[]? Choices = null);

    /// <summary>Everything the two settings pages can change, in the order shown.</summary>
    private static readonly Dictionary<string, Field[]> Sections = new(StringComparer.OrdinalIgnoreCase)
    {
        ["payments"] =
        [
            new("Payments:CashOnDelivery:Enabled", "Offer cash on delivery", "Cash on delivery", IntegrationFieldKind.Toggle),
            new("Payments:CashOnDelivery:RequireOtp", "Ask for a text-message code before accepting the order", "Cash on delivery", IntegrationFieldKind.Toggle,
                "Stops fake orders: the customer types the code sent to their phone."),

            new("Payments:JazzCash:Enabled", "Offer JazzCash", "JazzCash", IntegrationFieldKind.Toggle),
            new("Payments:JazzCash:Sandbox", "Sandbox (test) mode", "JazzCash", IntegrationFieldKind.Toggle,
                "Keep this on until JazzCash gives you live merchant details. No real money moves in sandbox."),
            new("Payments:JazzCash:MerchantId", "Merchant ID", "JazzCash", IntegrationFieldKind.Text),
            new("Payments:JazzCash:Password", "Password", "JazzCash", IntegrationFieldKind.Secret),
            new("Payments:JazzCash:IntegritySalt", "Integrity salt", "JazzCash", IntegrationFieldKind.Secret),

            new("Payments:Easypaisa:Enabled", "Offer Easypaisa", "Easypaisa", IntegrationFieldKind.Toggle),
            new("Payments:Easypaisa:Sandbox", "Sandbox (test) mode", "Easypaisa", IntegrationFieldKind.Toggle,
                "Keep this on until Easypaisa gives you live store details."),
            new("Payments:Easypaisa:StoreId", "Store ID", "Easypaisa", IntegrationFieldKind.Text),
            new("Payments:Easypaisa:HashKey", "Hash key", "Easypaisa", IntegrationFieldKind.Secret),
            new("Payments:Easypaisa:AccountNumber", "Account number (for payment checks)", "Easypaisa", IntegrationFieldKind.Text),
            new("Payments:Easypaisa:ApiUsername", "API username", "Easypaisa", IntegrationFieldKind.Text),
            new("Payments:Easypaisa:ApiPassword", "API password", "Easypaisa", IntegrationFieldKind.Secret)
        ],
        ["messages"] =
        [
            new("Email:Enabled", "Send real emails", "Email (Gmail)", IntegrationFieldKind.Toggle,
                "While off, emails are only written to the log (test mode)."),
            new("Email:Host", "SMTP server", "Email (Gmail)", IntegrationFieldKind.Text, "Gmail: smtp.gmail.com"),
            new("Email:Port", "Port", "Email (Gmail)", IntegrationFieldKind.Number, "Gmail: 587"),
            new("Email:UseStartTls", "Use STARTTLS", "Email (Gmail)", IntegrationFieldKind.Toggle),
            new("Email:Username", "Username", "Email (Gmail)", IntegrationFieldKind.Text, "The Gmail address that sends the emails."),
            new("Email:Password", "App password", "Email (Gmail)", IntegrationFieldKind.Secret,
                "A Google \"App password\" (16 letters), not the normal Gmail password."),
            new("Email:FromEmail", "From address", "Email (Gmail)", IntegrationFieldKind.Text),
            new("Email:FromName", "From name", "Email (Gmail)", IntegrationFieldKind.Text),

            new("Sms:Provider", "How texts are sent", "Text messages (SMS)", IntegrationFieldKind.Choice,
                "LogOnly = test mode (texts are only logged). HttpGateway = a Pakistani SMS gateway with a web API.", ["LogOnly", "HttpGateway"]),
            new("Sms:SenderId", "Sender name", "Text messages (SMS)", IntegrationFieldKind.Text),
            new("Sms:ApiKey", "API key", "Text messages (SMS)", IntegrationFieldKind.Secret),
            new("Sms:ApiUrl", "Gateway address", "Text messages (SMS)", IntegrationFieldKind.Text,
                "With {apiKey}, {sender}, {to} and {message} where the gateway wants them."),
            new("Sms:HttpMethod", "Send with", "Text messages (SMS)", IntegrationFieldKind.Choice, null, ["GET", "POST"])
        ]
    };

    public async Task<IntegrationSettingsDto?> GetAsync(string section, CancellationToken ct = default)
    {
        if (!Sections.TryGetValue(section, out var fields)) return null;
        var saved = (await repository.GetAllAsync(s => s.Group == Group, ct: ct)).ToDictionary(s => s.Key, StringComparer.OrdinalIgnoreCase);

        return new IntegrationSettingsDto
        {
            Section = section.ToLowerInvariant(),
            Fields = fields.Select(f =>
            {
                var effective = configuration[f.Key];
                return new IntegrationFieldDto
                {
                    Key = f.Key,
                    Label = f.Label,
                    Group = f.Group,
                    Help = f.Help,
                    Kind = f.Kind,
                    Choices = f.Choices?.ToList() ?? [],
                    Value = f.Kind == IntegrationFieldKind.Secret ? null : effective,
                    IsSet = !string.IsNullOrEmpty(effective),
                    SavedHere = saved.TryGetValue(f.Key, out var row) && row.Value is not null
                };
            }).ToList()
        };
    }

    public async Task<ServiceResult> SaveAsync(string section, IReadOnlyDictionary<string, string?> values, CancellationToken ct = default)
    {
        if (!Sections.TryGetValue(section, out var fields)) return ServiceResult.Failure("Unknown settings page.");

        var clean = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var errors = new List<string>();
        foreach (var field in fields)
        {
            values.TryGetValue(field.Key, out var raw);
            var value = raw?.Trim();
            switch (field.Kind)
            {
                case IntegrationFieldKind.Toggle:
                    value = string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) ? "true" : "false";
                    break;
                case IntegrationFieldKind.Number when !string.IsNullOrEmpty(value):
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) || n is < 1 or > 65535)
                        errors.Add($"{field.Label}: enter a number from 1 to 65535.");
                    break;
                case IntegrationFieldKind.Choice when !string.IsNullOrEmpty(value):
                    if (field.Choices?.Contains(value) != true) errors.Add($"{field.Label}: choose one of the options.");
                    break;
            }
            clean[field.Key] = value;
        }

        // Settings that only make sense together.
        string? After(string key) => !string.IsNullOrEmpty(clean.GetValueOrDefault(key)) ? clean[key]
            : Sections[section].First(f => f.Key == key).Kind == IntegrationFieldKind.Secret ? configuration[key] : null;
        if (section.Equals("messages", StringComparison.OrdinalIgnoreCase))
        {
            if (clean["Email:Enabled"] == "true" && (string.IsNullOrEmpty(After("Email:Username")) || string.IsNullOrEmpty(After("Email:Password")) || string.IsNullOrEmpty(After("Email:FromEmail"))))
                errors.Add("To send real emails, fill in the username, app password and from address.");
            if (!string.IsNullOrEmpty(clean["Email:FromEmail"]) && !MailAddress.TryCreate(clean["Email:FromEmail"], out _))
                errors.Add("The from address is not a valid email.");
            if (clean["Sms:Provider"] == "HttpGateway" && string.IsNullOrEmpty(After("Sms:ApiUrl")))
                errors.Add("To send real texts, fill in the gateway address.");
        }
        if (errors.Count > 0) return ServiceResult.Failure(errors.ToArray());

        foreach (var field in fields)
        {
            var value = clean[field.Key];
            if (field.Kind == IntegrationFieldKind.Secret && string.IsNullOrEmpty(value)) continue; // keep the saved secret
            await WriteAsync(field.Key, string.IsNullOrEmpty(value) ? null : value, field.Kind == IntegrationFieldKind.Secret, ct);
        }

        await ApplyToConfigurationAsync(ct);
        logger.LogInformation("Integration settings saved: {Section}", section);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ResetAsync(string key, CancellationToken ct = default)
    {
        if (!Sections.Values.SelectMany(f => f).Any(f => f.Key.Equals(key, StringComparison.OrdinalIgnoreCase)))
            return ServiceResult.Failure("Unknown setting.");

        var row = await repository.GetByKeyAsync(key, ct);
        if (row is not null) await repository.DeleteAsync(row.Id, ct);
        await ApplyToConfigurationAsync(ct);
        return ServiceResult.Success();
    }

    public async Task ApplyToConfigurationAsync(CancellationToken ct = default)
    {
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in await repository.GetAllAsync(s => s.Group == Group, ct: ct))
        {
            if (string.IsNullOrEmpty(row.Value)) continue;
            if (!row.IsSecret)
            {
                values[row.Key] = row.Value;
                continue;
            }
            try
            {
                values[row.Key] = Protector.Unprotect(row.Value);
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                // The encryption keys changed (e.g. a new server): ask the admin to type it again.
                logger.LogWarning("Saved setting {Key} could not be decrypted; enter it again in the admin", row.Key);
            }
        }
        storeConfiguration.Replace(values);
    }

    private async Task WriteAsync(string key, string? value, bool secret, CancellationToken ct)
    {
        var stored = value is not null && secret ? Protector.Protect(value) : value;
        var existing = await repository.GetByKeyAsync(key, ct, includeInactive: true);
        if (existing is null)
        {
            await repository.PostAsync(new StoreSetting { Key = key, Value = stored, Group = Group, IsSecret = secret, Description = "Saved in the admin" }, ct);
            return;
        }
        await repository.PatchAsync(existing.Id, s =>
        {
            s.Value = stored;
            s.IsSecret = secret;
            s.Group = Group;
            s.IsActive = true;
        }, ct);
    }
}
