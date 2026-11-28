using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class ProductRepository(ApplicationDbContext context) : GenericRepository<Product>(context), IProductRepository
{
    public Task<Product?> GetBySlugWithDetailsAsync(string slug, CancellationToken ct = default) =>
        Query()
            .Where(p => p.Slug == slug && p.IsPublished)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images.Where(i => i.IsActive).OrderBy(i => i.SortOrder))
            .Include(p => p.Options.Where(o => o.IsActive).OrderBy(o => o.SortOrder))
                .ThenInclude(o => o.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder))
            .Include(p => p.Variants.Where(v => v.IsActive))
                .ThenInclude(v => v.OptionValues)
            .AsSplitQuery()
            .FirstOrDefaultAsync(ct);
}
