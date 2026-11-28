using AutoMapper;
using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.ViewModels.Cart;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Cart DTOs → the ViewModels used by the cart drawer and the cart page.</summary>
public class CartViewProfile : Profile
{
    public const string FreeText = "Free";

    public CartViewProfile()
    {
        CreateMap<CartLineDto, CartLineViewModel>()
            .ForMember(d => d.ProductUrl, o => o.MapFrom(s => CatalogViewProfile.ProductUrl(s.ProductSlug)))
            .ForMember(d => d.VariantTitle, o => o.MapFrom(s => VariantLabel(s.VariantTitle)))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.ImageUrl) ? CatalogViewProfile.PlaceholderImage : s.ImageUrl))
            .ForMember(d => d.UnitPriceText, o => o.MapFrom(s => MoneyFormatter.Format(s.UnitPrice)))
            .ForMember(d => d.CompareAtPriceText, o => o.MapFrom(s => s.CompareAtPrice > s.UnitPrice ? MoneyFormatter.Format(s.CompareAtPrice) : null))
            .ForMember(d => d.LineTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.LineTotal)))
            .ForMember(d => d.MaxQuantity, o => o.MapFrom(s => Math.Max(1, s.MaxQuantity)))
            .ForMember(d => d.CanDecrease, o => o.MapFrom(s => s.IsAvailable && s.Quantity > 1))
            .ForMember(d => d.CanIncrease, o => o.MapFrom(s => s.IsAvailable && s.Quantity < s.MaxQuantity));

        CreateMap<CartDto, CartViewModel>()
            .ForMember(d => d.SubtotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.Subtotal)))
            .ForMember(d => d.DiscountCode, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.DiscountCode) ? null : s.DiscountCode))
            .ForMember(d => d.HasDiscount, o => o.MapFrom(s => s.DiscountTotal > 0))
            .ForMember(d => d.DiscountTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.DiscountTotal)))
            .ForMember(d => d.ShippingText, o => o.MapFrom(s => s.ShippingFee > 0 ? MoneyFormatter.Format(s.ShippingFee) : FreeText))
            .ForMember(d => d.IsFreeShipping, o => o.MapFrom(s => s.ShippingFee <= 0))
            .ForMember(d => d.HasFreeShippingOffer, o => o.MapFrom(s => s.FreeShippingAbove.HasValue))
            .ForMember(d => d.FreeShippingAboveText, o => o.MapFrom(s => MoneyFormatter.Format(s.FreeShippingAbove)))
            .ForMember(d => d.AmountToFreeShippingText, o => o.MapFrom(s => s.FreeShippingAbove.HasValue && s.AmountToFreeShipping > 0 ? MoneyFormatter.Format(s.AmountToFreeShipping) : null))
            .ForMember(d => d.FreeShippingPercent, o => o.MapFrom(s => FreeShippingPercent(s)))
            .ForMember(d => d.GrandTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.GrandTotal)))
            .ForMember(d => d.HasUnavailableItems, o => o.MapFrom(s => s.Lines.Any(l => !l.IsAvailable)));
    }

    /// <summary>Single-variant products have no useful variant name ("Default"), so hide it.</summary>
    private static string? VariantLabel(string? title) =>
        string.IsNullOrWhiteSpace(title) || title.Equals("Default", StringComparison.OrdinalIgnoreCase) ? null : title;

    /// <summary>How full the free delivery bar is: 100 once unlocked, 0 when the store has no free delivery.</summary>
    public static int FreeShippingPercent(CartDto cart)
    {
        if (cart.FreeShippingAbove is not decimal target || target <= 0) return 0;
        if (cart.AmountToFreeShipping <= 0) return 100;
        var reached = (target - cart.AmountToFreeShipping) / target * 100;
        return (int)Math.Clamp(Math.Floor(reached), 0, 99);
    }
}
