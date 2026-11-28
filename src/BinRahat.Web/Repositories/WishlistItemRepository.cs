using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class WishlistItemRepository(ApplicationDbContext context) : GenericRepository<WishlistItem>(context), IWishlistItemRepository
{
    public async Task<HashSet<int>> GetProductIdsAsync(string userId, CancellationToken ct = default) =>
        (await Query().Where(w => w.UserId == userId).Select(w => w.ProductId).ToListAsync(ct)).ToHashSet();

    public Task<WishlistItem?> FindAsync(string userId, int productId, CancellationToken ct = default) =>
        Query(includeInactive: true).FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId, ct);
}
