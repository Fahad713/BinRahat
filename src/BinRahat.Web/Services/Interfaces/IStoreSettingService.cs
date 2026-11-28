using BinRahat.Web.Models.DTOs.StoreSetting;

namespace BinRahat.Web.Services.Interfaces;

public interface IStoreSettingService
{
    /// <summary>Store details (cached for a few minutes).</summary>
    Task<StoreInfoDto> GetStoreInfoAsync(CancellationToken ct = default);

    /// <summary>Changes one setting and clears the cache.</summary>
    Task SetValueAsync(string key, string? value, CancellationToken ct = default);
}
