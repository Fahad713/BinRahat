using AutoMapper;
using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Repositories;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Sales;

/// <inheritdoc cref="ICartService"/>
public class CartService(
    ICartRepository carts,
    ICartItemRepository cartItems,
    IProductVariantRepository variants,
    IPricingService pricing,
    ICartTokenStore tokenStore,
    ICurrentUserService currentUser,
    IOptionsMonitor<CheckoutSettings> options,
    IMapper mapper) : ICartService
{
    private int MaxPerLine => Math.Max(1, options.CurrentValue.MaxQuantityPerLine);

    public async Task<CartDto> GetCartAsync(CancellationToken ct = default)
    {
        var cart = await ResolveCartAsync(ct);
        return await BuildAsync(cart, ct);
    }

    public async Task<int> GetCountAsync(CancellationToken ct = default)
    {
        var cart = await ResolveCartAsync(ct);
        return cart?.Items.Sum(i => i.Quantity) ?? 0;
    }

    public async Task<ServiceResult<CartDto>> AddAsync(int productVariantId, int quantity, CancellationToken ct = default)
    {
        if (quantity < 1) return ServiceResult<CartDto>.Failure("Choose a quantity of at least 1.");

        var variant = await variants.GetPurchasableAsync(productVariantId, ct);
        if (variant is null) return ServiceResult<CartDto>.Failure("This item is no longer available.");
        if (variant.StockQuantity <= 0) return ServiceResult<CartDto>.Failure("Sorry, this item is sold out.");

        var cart = await ResolveCartAsync(ct) ?? await CreateCartAsync(ct);
        var max = Math.Min(MaxPerLine, variant.StockQuantity);
        var existing = cart.Items.FirstOrDefault(i => i.ProductVariantId == productVariantId);

        if (existing is not null)
        {
            if (existing.Quantity >= max)
                return ServiceResult<CartDto>.Failure($"You already have the most we can sell of this item ({max}).");
            await cartItems.PatchAsync(existing.Id, i => i.Quantity = Math.Min(max, i.Quantity + quantity), ct);
        }
        else
        {
            await cartItems.PostAsync(new CartItem { CartId = cart.Id, ProductVariantId = productVariantId, Quantity = Math.Min(max, quantity) }, ct);
        }

        return ServiceResult<CartDto>.Success(await GetCartAsync(ct));
    }

    public async Task<ServiceResult<CartDto>> UpdateQuantityAsync(int itemId, int quantity, CancellationToken ct = default)
    {
        if (quantity <= 0) return await RemoveAsync(itemId, ct);

        var cart = await ResolveCartAsync(ct);
        var item = cart?.Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null) return ServiceResult<CartDto>.Failure("That item is no longer in your cart.");

        var max = Math.Max(1, Math.Min(MaxPerLine, item.ProductVariant.StockQuantity));
        await cartItems.PatchAsync(item.Id, i => i.Quantity = Math.Min(max, quantity), ct);

        var updated = await GetCartAsync(ct);
        if (quantity > max) updated.Warnings.Add($"Only {max} available, so the quantity was set to {max}.");
        return ServiceResult<CartDto>.Success(updated);
    }

    public async Task<ServiceResult<CartDto>> RemoveAsync(int itemId, CancellationToken ct = default)
    {
        var cart = await ResolveCartAsync(ct);
        if (cart is null || cart.Items.All(i => i.Id != itemId))
            return ServiceResult<CartDto>.Failure("That item is no longer in your cart.");

        await cartItems.DeleteAsync(itemId, ct);
        return ServiceResult<CartDto>.Success(await GetCartAsync(ct));
    }

    public async Task<ServiceResult<CartDto>> ApplyDiscountAsync(string code, CancellationToken ct = default)
    {
        var cart = await ResolveCartAsync(ct);
        if (cart is null || cart.Items.Count == 0) return ServiceResult<CartDto>.Failure("Add something to your cart first.");

        var current = await BuildAsync(cart, ct);
        var discount = await pricing.ValidateDiscountAsync(code, current.Subtotal, ct);
        if (!discount.Succeeded) return ServiceResult<CartDto>.Failure(discount.Errors.ToArray());

        await carts.PatchAsync(cart.Id, c => c.DiscountCodeText = discount.Data!.Code, ct);
        return ServiceResult<CartDto>.Success(await GetCartAsync(ct));
    }

    public async Task<ServiceResult<CartDto>> RemoveDiscountAsync(CancellationToken ct = default)
    {
        var cart = await ResolveCartAsync(ct);
        if (cart is not null) await carts.PatchAsync(cart.Id, c => c.DiscountCodeText = null, ct);
        return ServiceResult<CartDto>.Success(await GetCartAsync(ct));
    }

    // ---------- Helpers ----------

    /// <summary>
    /// The cart for this visitor: the account's cart when signed in (a guest cart from before
    /// signing in is merged into it), otherwise the cart named by the cookie. Null when none exists yet.
    /// </summary>
    private async Task<Cart?> ResolveCartAsync(CancellationToken ct)
    {
        var token = tokenStore.Get();
        var guestCart = token is Guid t ? await carts.GetByTokenWithItemsAsync(t, ct) : null;
        var userId = currentUser.IsAuthenticated ? currentUser.UserId : null;
        if (userId is null) return guestCart?.UserId is null ? guestCart : null;

        var userCart = await carts.GetByUserWithItemsAsync(userId, ct);
        if (guestCart is null || guestCart.Id == userCart?.Id) return userCart;
        if (guestCart.UserId is not null && guestCart.UserId != userId) return userCart;

        if (userCart is null)
        {
            await carts.PatchAsync(guestCart.Id, c => c.UserId = userId, ct);
            return await carts.GetByTokenWithItemsAsync(guestCart.CartToken, ct);
        }

        await carts.MergeAsync(guestCart.Id, userCart.Id, ct);
        tokenStore.Set(userCart.CartToken);
        return await carts.GetByUserWithItemsAsync(userId, ct);
    }

    private async Task<Cart> CreateCartAsync(CancellationToken ct)
    {
        var cart = new Cart { UserId = currentUser.IsAuthenticated ? currentUser.UserId : null };
        await carts.PostAsync(cart, ct);
        tokenStore.Set(cart.CartToken);
        cart.Items = new List<CartItem>();
        return cart;
    }

    /// <summary>Maps the lines, lowers quantities above the stock left, and works out the totals.</summary>
    private async Task<CartDto> BuildAsync(Cart? cart, CancellationToken ct)
    {
        var dto = new CartDto();
        if (cart is null) return dto;

        dto.CartId = cart.Id;
        dto.DiscountCode = cart.DiscountCodeText;
        dto.Lines = mapper.Map<List<CartLineDto>>(cart.Items);

        foreach (var line in dto.Lines)
        {
            var item = cart.Items.First(i => i.Id == line.ItemId);
            var forSale = item.ProductVariant.IsActive && item.ProductVariant.Product.IsActive && item.ProductVariant.Product.IsPublished;
            line.MaxQuantity = Math.Max(0, Math.Min(MaxPerLine, line.StockQuantity));
            line.IsAvailable = forSale && line.StockQuantity > 0;

            if (!line.IsAvailable)
            {
                dto.Warnings.Add($"{line.ProductName} is sold out. Remove it to check out.");
            }
            else if (line.Quantity > line.MaxQuantity)
            {
                var max = line.MaxQuantity;
                await cartItems.PatchAsync(line.ItemId, i => i.Quantity = max, ct);
                dto.Warnings.Add($"Only {max} of {line.ProductName} left, so we lowered the quantity.");
                line.Quantity = max;
            }

            line.LineTotal = line.UnitPrice * line.Quantity;
        }

        await pricing.ApplyTotalsAsync(dto, ct);
        return dto;
    }
}
