using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class BrandRepository(ApplicationDbContext context) : GenericRepository<Brand>(context), IBrandRepository
{
    public async Task<IReadOnlyList<Brand>> GetForHomeAsync(CancellationToken ct = default) =>
        await Query().Where(b => b.ShowOnHome).OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync(ct);
}
