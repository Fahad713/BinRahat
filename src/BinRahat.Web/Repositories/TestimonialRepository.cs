using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class TestimonialRepository(ApplicationDbContext context) : GenericRepository<Testimonial>(context), ITestimonialRepository
{
    public async Task<IReadOnlyList<Testimonial>> GetForHomeAsync(CancellationToken ct = default) =>
        await Query().OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync(ct);
}
