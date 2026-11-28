using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class HeroSlideRepository(ApplicationDbContext context) : GenericRepository<HeroSlide>(context), IHeroSlideRepository
{
    public async Task<IReadOnlyList<HeroSlide>> GetForHomeAsync(CancellationToken ct = default) =>
        await Query().OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync(ct);
}
