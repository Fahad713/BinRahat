using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class CartRepository(ApplicationDbContext context) : GenericRepository<Cart>(context), ICartRepository
{
    private IQueryable<Cart> WithItems() =>
        Query()
            .Include(c => c.Items.Where(i => i.IsActive).OrderBy(i => i.CreatedAt))
                .ThenInclude(i => i.ProductVariant).ThenInclude(v => v.Image)
            .Include(c => c.Items.Where(i => i.IsActive).OrderBy(i => i.CreatedAt))
                .ThenInclude(i => i.ProductVariant).ThenInclude(v => v.Product)
                .ThenInclude(p => p.Images.Where(img => img.IsActive).OrderByDescending(img => img.IsPrimary).ThenBy(img => img.SortOrder))
            .AsSplitQuery();

    public Task<Cart?> GetByTokenWithItemsAsync(Guid token, CancellationToken ct = default) =>
        WithItems().FirstOrDefaultAsync(c => c.CartToken == token, ct);

    public Task<Cart?> GetByUserWithItemsAsync(string userId, CancellationToken ct = default) =>
        WithItems().Where(c => c.UserId == userId).OrderByDescending(c => c.CreatedAt).FirstOrDefaultAsync(ct);

    public async Task MergeAsync(int fromCartId, int intoCartId, CancellationToken ct = default)
    {
        var lines = await Context.CartItems.Where(i => i.IsActive && (i.CartId == fromCartId || i.CartId == intoCartId)).ToListAsync(ct);
        var target = lines.Where(i => i.CartId == intoCartId).ToList();

        foreach (var line in lines.Where(i => i.CartId == fromCartId))
        {
            var same = target.FirstOrDefault(t => t.ProductVariantId == line.ProductVariantId);
            if (same is null)
            {
                line.CartId = intoCartId;
            }
            else
            {
                same.Quantity += line.Quantity;
                line.IsActive = false;
            }
        }

        var from = await Context.Carts.FirstOrDefaultAsync(c => c.Id == fromCartId, ct);
        if (from is not null) from.IsActive = false;
        await Context.SaveChangesAsync(ct);
    }
}
