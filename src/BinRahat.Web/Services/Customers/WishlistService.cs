using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Customers;

/// <summary>Wishlist for signed-in customers. Removing an item soft-deletes it; adding it again restores the row.</summary>
public class WishlistService(
    IWishlistItemRepository wishlist,
    IProductRepository products,
    ICurrentUserService currentUser) : IWishlistService
{
    private HashSet<int>? _cached; // One lookup per request (the service is scoped).

    public async Task<HashSet<int>> GetProductIdsAsync(CancellationToken ct = default)
    {
        if (_cached is not null) return _cached;
        _cached = currentUser.IsAuthenticated && currentUser.UserId is string userId
            ? await wishlist.GetProductIdsAsync(userId, ct)
            : [];
        return _cached;
    }

    public async Task<ServiceResult<bool>> ToggleAsync(int productId, CancellationToken ct = default)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is not string userId)
            return ServiceResult<bool>.Failure("Sign in to save items to your wishlist.");
        if (!await products.ExistsAsync(p => p.Id == productId && p.IsPublished, ct: ct))
            return ServiceResult<bool>.Failure("Product not found.");

        _cached = null;
        var existing = await wishlist.FindAsync(userId, productId, ct);
        if (existing is null)
        {
            await wishlist.PostAsync(new WishlistItem { UserId = userId, ProductId = productId }, ct);
            return ServiceResult<bool>.Success(true);
        }

        if (existing.IsActive)
        {
            await wishlist.DeleteAsync(existing.Id, ct);
            return ServiceResult<bool>.Success(false);
        }

        await wishlist.RestoreAsync(existing.Id, ct);
        return ServiceResult<bool>.Success(true);
    }
}
