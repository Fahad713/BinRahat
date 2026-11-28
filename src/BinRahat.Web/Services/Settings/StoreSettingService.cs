using AutoMapper;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BinRahat.Web.Services.Settings;

public class StoreSettingService(
    IStoreSettingRepository repository,
    IMapper mapper,
    IMemoryCache cache) : IStoreSettingService
{
    private const string CacheKey = "store-info";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public async Task<StoreInfoDto> GetStoreInfoAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(CacheKey, out StoreInfoDto? cached) && cached is not null) return cached;

        var settings = await repository.GetAllAsDictionaryAsync(ct);
        var info = mapper.Map<StoreInfoDto>(settings);
        cache.Set(CacheKey, info, CacheDuration);
        return info;
    }

    public async Task SetValueAsync(string key, string? value, CancellationToken ct = default)
    {
        var existing = await repository.GetByKeyAsync(key, ct);
        if (existing is null)
        {
            await repository.PostAsync(new StoreSetting { Key = key, Value = value }, ct);
        }
        else
        {
            await repository.PatchAsync(existing.Id, s => s.Value = value, ct);
        }

        cache.Remove(CacheKey);
    }
}
