using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class CatalogAttributeRepository(ApplicationDbContext context) : GenericRepository<CatalogAttribute>(context), ICatalogAttributeRepository
{
    protected override IQueryable<CatalogAttribute> ListQuery(bool includeInactive) =>
        Query(includeInactive).Include(a => a.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder));

    public Task<CatalogAttribute?> GetWithValuesAsync(int id, CancellationToken ct = default) =>
        ListQuery(includeInactive: true).FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<CatalogAttribute>> GetActiveWithValuesAsync(CancellationToken ct = default) =>
        await ListQuery(includeInactive: false).OrderBy(a => a.SortOrder).ThenBy(a => a.Name).ToListAsync(ct);

    public async Task ReplaceValuesAsync(int attributeId, IReadOnlyList<(string Value, string? ColorHex)> values, CancellationToken ct = default)
    {
        var existing = await Context.CatalogAttributeValues.Where(v => v.CatalogAttributeId == attributeId).ToListAsync(ct);
        for (var i = 0; i < values.Count; i++)
        {
            var (value, hex) = values[i];
            var row = existing.FirstOrDefault(v => string.Equals(v.Value, value, StringComparison.OrdinalIgnoreCase));
            if (row is null)
            {
                Context.CatalogAttributeValues.Add(new CatalogAttributeValue { CatalogAttributeId = attributeId, Value = value, ColorHex = hex, SortOrder = i });
                continue;
            }
            row.Value = value;
            row.ColorHex = hex;
            row.SortOrder = i;
            row.IsActive = true;
        }

        foreach (var row in existing.Where(r => !values.Any(v => string.Equals(v.Value, r.Value, StringComparison.OrdinalIgnoreCase))))
            row.IsActive = false;

        await Context.SaveChangesAsync(ct);
    }
}
