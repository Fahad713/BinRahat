using System.Text.Json;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Product DTOs → the shared card and purchase-panel ViewModels.</summary>
public class CatalogViewProfile : Profile
{
    public const string PlaceholderImage = "/images/sample/placeholder.svg";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public CatalogViewProfile()
    {
        CreateMap<SwatchDto, SwatchViewModel>();

        CreateMap<ProductCardDto, ProductCardViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => ProductUrl(s.Slug)))
            .ForMember(d => d.PriceText, o => o.MapFrom(s => MoneyFormatter.Format(s.Price)))
            .ForMember(d => d.CompareAtPriceText, o => o.MapFrom(s => s.CompareAtPrice > s.Price ? MoneyFormatter.Format(s.CompareAtPrice) : null))
            .ForMember(d => d.IsOnSale, o => o.MapFrom(s => s.CompareAtPrice > s.Price))
            .ForMember(d => d.DiscountPercent, o => o.MapFrom(s => MoneyFormatter.DiscountPercent(s.Price, s.CompareAtPrice)))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.PrimaryImageUrl ?? PlaceholderImage))
            .ForMember(d => d.ImageAlt, o => o.MapFrom(s => s.PrimaryImageAlt ?? s.Name))
            .ForMember(d => d.IsSoldOut, o => o.MapFrom(s => !s.InStock));

        CreateMap<ProductImageDto, ProductImageViewModel>()
            .ForMember(d => d.Alt, o => o.MapFrom(s => s.AltText ?? string.Empty));

        CreateMap<ProductOptionValueDto, ProductOptionValueViewModel>()
            .ForMember(d => d.Hex, o => o.MapFrom(s => s.ColorHex));

        CreateMap<ProductOptionDto, ProductOptionViewModel>()
            .ForMember(d => d.IsColour, o => o.MapFrom(s => ProductRepository.ColourOptionNames.Contains(s.Name)));

        CreateMap<ProductDetailDto, ProductPurchaseViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => ProductUrl(s.Slug)))
            .ForMember(d => d.PriceText, o => o.MapFrom(s => MoneyFormatter.Format(s.Price)))
            .ForMember(d => d.CompareAtPriceText, o => o.MapFrom(s => s.CompareAtPrice > s.Price ? MoneyFormatter.Format(s.CompareAtPrice) : null))
            .ForMember(d => d.DiscountPercent, o => o.MapFrom(s => MoneyFormatter.DiscountPercent(s.Price, s.CompareAtPrice)))
            .ForMember(d => d.VariantsJson, o => o.MapFrom(s => VariantsToJson(s)))
            .ForMember(d => d.DefaultVariantId, o => o.MapFrom(s => DefaultVariant(s)))
            .AfterMap((src, dest) =>
            {
                foreach (var image in dest.Images.Where(i => string.IsNullOrWhiteSpace(i.Alt))) image.Alt = src.Name;
                if (dest.Images.Count == 0) dest.Images.Add(new ProductImageViewModel { Url = PlaceholderImage, Alt = src.Name });
            });
    }

    public static string ProductUrl(string slug) => "/products/" + slug;

    /// <summary>The variant picked when the page opens: the default one if in stock, else the first in stock.</summary>
    private static int? DefaultVariant(ProductDetailDto product) =>
        (product.Variants.FirstOrDefault(v => v.IsDefault && v.StockQuantity > 0)
         ?? product.Variants.FirstOrDefault(v => v.StockQuantity > 0)
         ?? product.Variants.FirstOrDefault())?.Id;

    private static string VariantsToJson(ProductDetailDto product) =>
        JsonSerializer.Serialize(product.Variants.Select(v => new
        {
            id = v.Id,
            sku = v.Sku,
            title = v.Title,
            price = MoneyFormatter.Format(v.Price),
            was = v.CompareAtPrice > v.Price ? MoneyFormatter.Format(v.CompareAtPrice) : null,
            off = MoneyFormatter.DiscountPercent(v.Price, v.CompareAtPrice),
            stock = v.StockQuantity,
            low = v.LowStockThreshold,
            image = v.ProductImageId,
            values = v.OptionValueIds
        }), Json);
}
