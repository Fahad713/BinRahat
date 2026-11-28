using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

public interface IWishlistService
{
    /// <summary>Product ids on the signed-in customer's wishlist (empty for guests).</summary>
    Task<HashSet<int>> GetProductIdsAsync(CancellationToken ct = default);

    /// <summary>Adds or removes a product. Data is true when the product is now on the wishlist.</summary>
    Task<ServiceResult<bool>> ToggleAsync(int productId, CancellationToken ct = default);
}
