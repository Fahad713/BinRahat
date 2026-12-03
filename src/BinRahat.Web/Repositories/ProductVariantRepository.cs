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

    private IQueryable<ProductVariant> Alerting() =>
        Query().Where(v => v.Product.IsActive && v.StockQuantity <= v.LowStockThreshold);

    public async Task<IReadOnlyList<ProductVariant>> GetLowStockAsync(int take, CancellationToken ct = default) =>
        await Alerting()
            .Include(v => v.Product)
            .OrderBy(v => v.StockQuantity).ThenBy(v => v.Product.Name)
            .Take(take)
            .ToListAsync(ct);

    public async Task<(int Low, int SoldOut)> CountStockAlertsAsync(CancellationToken ct = default)
    {
        var soldOut = await Alerting().CountAsync(v => v.StockQuantity <= 0, ct);
        var low = await Alerting().CountAsync(v => v.StockQuantity > 0, ct);
        return (low, soldOut);
    }
}
