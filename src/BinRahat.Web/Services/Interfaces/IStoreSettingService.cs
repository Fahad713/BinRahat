using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Settings;
using BinRahat.Web.Models.DTOs.StoreSetting;

namespace BinRahat.Web.Services.Interfaces;

public interface IStoreSettingService
{
    /// <summary>Store details (cached for a few minutes).</summary>
    Task<StoreInfoDto> GetStoreInfoAsync(CancellationToken ct = default);

    /// <summary>Changes one setting and clears the cache.</summary>
    Task SetValueAsync(string key, string? value, CancellationToken ct = default);

    /// <summary>Admin: saves the store details, contact, social links and shipping (checked first).</summary>
    Task<ServiceResult> SaveStoreSettingsAsync(StoreSettingsEditDto dto, CancellationToken ct = default);

    /// <summary>Admin: the announcement bar text (empty hides the bar).</summary>
    Task<ServiceResult> SaveAnnouncementAsync(string? text, CancellationToken ct = default);
}

/// <summary>
/// Payment keys and email / SMS settings edited in the admin. Saved values are stored in the database
/// (passwords and keys encrypted) and override the server's configuration files straight away.
/// </summary>
public interface IIntegrationSettingsService
{
    /// <summary>"payments" or "messages".</summary>
    Task<IntegrationSettingsDto?> GetAsync(string section, CancellationToken ct = default);

    /// <summary>Saves the posted values (Key → value). An empty secret keeps the saved one.</summary>
    Task<ServiceResult> SaveAsync(string section, IReadOnlyDictionary<string, string?> values, CancellationToken ct = default);

    /// <summary>Clears one saved value so the server configuration applies again.</summary>
    Task<ServiceResult> ResetAsync(string key, CancellationToken ct = default);

    /// <summary>Loads the saved values into the app's configuration (on startup and after every save).</summary>
    Task ApplyToConfigurationAsync(CancellationToken ct = default);
}
