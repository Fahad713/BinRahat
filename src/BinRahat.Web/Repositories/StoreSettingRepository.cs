using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class StoreSettingRepository(ApplicationDbContext context) : GenericRepository<StoreSetting>(context), IStoreSettingRepository
{
    public async Task<IReadOnlyDictionary<string, string?>> GetAllAsDictionaryAsync(CancellationToken ct = default) =>
        await Query().ToDictionaryAsync(s => s.Key, s => s.Value, StringComparer.OrdinalIgnoreCase, ct);

    public Task<StoreSetting?> GetByKeyAsync(string key, CancellationToken ct = default, bool includeInactive = false) =>
        Query(includeInactive).FirstOrDefaultAsync(s => s.Key == key, ct);
}
