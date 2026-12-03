using BinRahat.Web.Models.Entities.Settings;

namespace BinRahat.Web.Repositories.Interfaces;

public interface IStoreSettingRepository : IGenericRepository<StoreSetting>
{
    /// <summary>All active settings as Key → Value.</summary>
    Task<IReadOnlyDictionary<string, string?>> GetAllAsDictionaryAsync(CancellationToken ct = default);

    Task<StoreSetting?> GetByKeyAsync(string key, CancellationToken ct = default, bool includeInactive = false);
}
