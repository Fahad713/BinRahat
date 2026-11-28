using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Discount codes and the delivery fee (flat fee, free above the amount set in the admin).</summary>
public interface IPricingService
{
    /// <summary>Checks a code against a subtotal: active, within its dates, under its usage limit and above its minimum.</summary>
    Task<ServiceResult<AppliedDiscountDto>> ValidateDiscountAsync(string code, decimal subtotal, CancellationToken ct = default);

    /// <summary>Fills the discount, delivery fee and grand total of <paramref name="cart"/> from its lines.</summary>
    Task ApplyTotalsAsync(CartDto cart, CancellationToken ct = default);
}
