using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class ContentPageRepository(ApplicationDbContext context) : GenericRepository<ContentPage>(context), IContentPageRepository
{
    public Task<ContentPage?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        Query().FirstOrDefaultAsync(p => p.Slug == slug, ct);
}
