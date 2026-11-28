using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Sales;

/// <summary>
/// Totals rules (PKR, whole rupees):
/// subtotal = sum of available lines; discount from the applied code;
/// delivery = flat fee, or free when (subtotal − discount) reaches "Shipping.FreeAbove".
/// </summary>
public class PricingService(
    IDiscountCodeRepository discountCodes,
    IStoreSettingService storeSettings,
    TimeProvider clock) : IPricingService
{
    public async Task<ServiceResult<AppliedDiscountDto>> ValidateDiscountAsync(string code, decimal subtotal, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(code)) return ServiceResult<AppliedDiscountDto>.Failure("Enter a discount code.");

        var discount = await discountCodes.GetByCodeAsync(code, ct);
        var now = clock.GetUtcNow().UtcDateTime;
        if (discount is null) return ServiceResult<AppliedDiscountDto>.Failure("That code isn't valid.");
        if (discount.StartsAt is DateTime starts && starts > now) return ServiceResult<AppliedDiscountDto>.Failure("That code isn't active yet.");
        if (discount.EndsAt is DateTime ends && ends < now) return ServiceResult<AppliedDiscountDto>.Failure("That code has expired.");
        if (discount.UsageLimit is int limit && discount.UsedCount >= limit)
            return ServiceResult<AppliedDiscountDto>.Failure("That code has been fully used.");
        if (discount.MinimumOrderAmount is decimal minimum && subtotal < minimum)
            return ServiceResult<AppliedDiscountDto>.Failure($"This code needs an order of at least {MoneyFormatter.Format(minimum)}.");

        var amount = discount.Type == DiscountType.Percentage ? subtotal * discount.Value / 100m : discount.Value;
        if (discount.MaximumDiscountAmount is decimal max) amount = Math.Min(amount, max);
        amount = Math.Round(Math.Clamp(amount, 0, subtotal), 0, MidpointRounding.AwayFromZero);

        return ServiceResult<AppliedDiscountDto>.Success(new AppliedDiscountDto
        {
            DiscountCodeId = discount.Id,
            Code = discount.Code,
            Amount = amount,
            Description = discount.Description
        });
    }

    public async Task ApplyTotalsAsync(CartDto cart, CancellationToken ct = default)
    {
        cart.ItemCount = cart.Lines.Sum(l => l.Quantity);
        cart.Subtotal = cart.Lines.Where(l => l.IsAvailable).Sum(l => l.LineTotal);
        cart.DiscountTotal = 0;
        cart.DiscountCodeId = null;
        cart.DiscountMessage = null;

        if (!string.IsNullOrWhiteSpace(cart.DiscountCode))
        {
            var discount = await ValidateDiscountAsync(cart.DiscountCode, cart.Subtotal, ct);
            if (discount.Succeeded)
            {
                cart.DiscountTotal = discount.Data!.Amount;
                cart.DiscountCodeId = discount.Data.DiscountCodeId;
            }
            else cart.DiscountMessage = discount.Errors.FirstOrDefault();
        }

        var info = await storeSettings.GetStoreInfoAsync(ct);
        var afterDiscount = cart.Subtotal - cart.DiscountTotal;
        var isFree = info.ShippingFreeAbove is decimal freeAbove && afterDiscount >= freeAbove;

        cart.FreeShippingAbove = info.ShippingFreeAbove;
        cart.ShippingFee = cart.Subtotal <= 0 || isFree ? 0 : info.ShippingFlatFee;
        cart.AmountToFreeShipping = info.ShippingFreeAbove is decimal threshold && !isFree && cart.Subtotal > 0
            ? threshold - afterDiscount
            : 0;
        cart.GrandTotal = afterDiscount + cart.ShippingFee;
    }
}
