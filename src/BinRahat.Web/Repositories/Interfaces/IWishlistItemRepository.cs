using BinRahat.Web.Models.Entities.Customers;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="WishlistItem"/>.</summary>
public interface IWishlistItemRepository : IGenericRepository<WishlistItem>
{
    /// <summary>The product ids on a customer's wishlist (active rows only).</summary>
    Task<HashSet<int>> GetProductIdsAsync(string userId, CancellationToken ct = default);

    /// <summary>The row for this customer and product, including a removed (inactive) one.</summary>
    Task<WishlistItem?> FindAsync(string userId, int productId, CancellationToken ct = default);
}
