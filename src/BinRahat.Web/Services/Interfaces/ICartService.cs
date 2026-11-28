using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// The shopping cart. Guests are recognised by a cart cookie; when a guest signs in their cart is
/// merged into their account's cart. Every method returns the whole cart with fresh totals.
/// </summary>
public interface ICartService
{
    Task<CartDto> GetCartAsync(CancellationToken ct = default);

    /// <summary>Pieces in the cart, for the bag icon.</summary>
    Task<int> GetCountAsync(CancellationToken ct = default);

    Task<ServiceResult<CartDto>> AddAsync(int productVariantId, int quantity, CancellationToken ct = default);

    /// <summary>Sets a line's quantity; 0 removes it.</summary>
    Task<ServiceResult<CartDto>> UpdateQuantityAsync(int itemId, int quantity, CancellationToken ct = default);

    Task<ServiceResult<CartDto>> RemoveAsync(int itemId, CancellationToken ct = default);

    Task<ServiceResult<CartDto>> ApplyDiscountAsync(string code, CancellationToken ct = default);

    Task<ServiceResult<CartDto>> RemoveDiscountAsync(CancellationToken ct = default);
}
