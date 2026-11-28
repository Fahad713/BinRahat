using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class ProductVariantRepository(ApplicationDbContext context) : GenericRepository<ProductVariant>(context), IProductVariantRepository
{
    public Task<ProductVariant?> GetPurchasableAsync(int variantId, CancellationToken ct = default) =>
        Query()
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == variantId && v.Product.IsActive && v.Product.IsPublished, ct);
}
