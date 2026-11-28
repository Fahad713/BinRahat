using BinRahat.Web.Models.Entities.Sales;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="Cart"/>: carts with their lines, variants and product photos.</summary>
public interface ICartRepository : IGenericRepository<Cart>
{
    /// <summary>A guest cart (by the token in the cart cookie) with its active lines.</summary>
    Task<Cart?> GetByTokenWithItemsAsync(Guid token, CancellationToken ct = default);

    /// <summary>A signed-in customer's newest cart with its active lines.</summary>
    Task<Cart?> GetByUserWithItemsAsync(string userId, CancellationToken ct = default);

    /// <summary>Moves the lines of <paramref name="fromCartId"/> into <paramref name="intoCartId"/> (quantities add up) and retires the old cart.</summary>
    Task MergeAsync(int fromCartId, int intoCartId, CancellationToken ct = default);
}
