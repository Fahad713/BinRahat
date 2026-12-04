using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Settings;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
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
        await WriteAsync(key, value, ct);
        cache.Remove(CacheKey);
    }

    public async Task<ServiceResult> SaveStoreSettingsAsync(StoreSettingsEditDto dto, CancellationToken ct = default)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.StoreName)) errors.Add("Enter the store name.");
        if (dto.ShippingFlatFee < 0) errors.Add("The delivery fee can't be negative.");
        if (dto.ShippingFreeAbove is < 0) errors.Add("The free delivery amount can't be negative.");
        if (!string.IsNullOrWhiteSpace(dto.ContactWhatsApp) && PhoneNumberHelper.NormalizePakistaniMobile(dto.ContactWhatsApp) is null)
            errors.Add("Enter WhatsApp as a Pakistani mobile number, e.g. 0300 1234567.");
        foreach (var (name, url) in new[] { ("Instagram", dto.InstagramUrl), ("Facebook", dto.FacebookUrl), ("TikTok", dto.TikTokUrl) })
            if (!string.IsNullOrWhiteSpace(url) && !url.Trim().StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                errors.Add($"The {name} link should start with https://");
        if (errors.Count > 0) return ServiceResult.Failure(errors.ToArray());

        var values = mapper.Map<Dictionary<string, string?>>(dto);
        foreach (var (key, value) in values) await WriteAsync(key, value, ct);
        cache.Remove(CacheKey);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> SaveAnnouncementAsync(string? text, CancellationToken ct = default)
    {
        var clean = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        if (clean is { Length: > 160 }) return ServiceResult.Failure("Keep the announcement under 160 characters so it fits on phones.");
        await SetValueAsync(StoreSettingKeys.AnnouncementText, clean, ct);
        return ServiceResult.Success();
    }

    private async Task WriteAsync(string key, string? value, CancellationToken ct)
    {
        var existing = await repository.GetByKeyAsync(key, ct, includeInactive: true);
        if (existing is null)
            await repository.PostAsync(new StoreSetting { Key = key, Value = value, Group = key.Split('.')[0] }, ct);
        else
            await repository.PatchAsync(existing.Id, s => s.Value = value, ct);
    }
}
