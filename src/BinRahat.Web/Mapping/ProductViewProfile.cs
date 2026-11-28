using System.Globalization;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Models.ViewModels.Product;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Product page: detail, reviews and store settings → the page ViewModels, and the review form → CreateReviewDto.</summary>
public class ProductViewProfile : Profile
{
    /// <summary>Top-level categories whose sized products are clothing (they get the size guide).</summary>
    private static readonly string[] ClothingCategorySlugs = ["men", "women"];

    public ProductViewProfile()
    {
        CreateMap<ProductDetailDto, ProductPageViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => CatalogViewProfile.ProductUrl(s.Slug)))
            .ForMember(d => d.Eyebrow, o => o.MapFrom(s => s.BrandName == null ? s.CategoryName : s.BrandName + " · " + s.CategoryName))
            .ForMember(d => d.DescriptionHtml, o => o.MapFrom(s => s.Description))
            .ForMember(d => d.Sku, o => o.MapFrom(s => DefaultSku(s)))
            .ForMember(d => d.ShowSizeGuide, o => o.MapFrom(s => ShowsSizeGuide(s)))
            .ForMember(d => d.PageTitle, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.MetaTitle) ? s.Name : s.MetaTitle))
            .ForMember(d => d.MetaDescription, o => o.MapFrom(s => MetaDescription(s)))
            .ForMember(d => d.Purchase, o => o.MapFrom(s => s))
            .ForMember(d => d.Breadcrumbs, o => o.MapFrom(s => Breadcrumbs(s)))
            .ForMember(d => d.Specifications, o => o.MapFrom(s => Specifications(s)))
            .ForMember(d => d.Offers, o => o.MapFrom(s => s.Variants))
            .ForMember(d => d.Shipping, o => o.Ignore())
            .ForMember(d => d.Reviews, o => o.Ignore())
            .ForMember(d => d.ReviewForm, o => o.Ignore())
            .ForMember(d => d.ReviewFormOpen, o => o.Ignore())
            .ForMember(d => d.Related, o => o.Ignore());

        CreateMap<ProductVariantDto, ProductOfferViewModel>()
            .ForMember(d => d.InStock, o => o.MapFrom(s => s.StockQuantity > 0));

        CreateMap<StoreInfoDto, ProductShippingViewModel>()
            .ForMember(d => d.FlatFeeText, o => o.MapFrom(s => s.ShippingFlatFee > 0 ? MoneyFormatter.Format(s.ShippingFlatFee) : null))
            .ForMember(d => d.FreeAboveText, o => o.MapFrom(s => s.ShippingFreeAbove > 0 ? MoneyFormatter.Format(s.ShippingFreeAbove) : null));

        CreateMap<ReviewSummaryDto, ProductReviewsViewModel>()
            .ForMember(d => d.AverageText, o => o.MapFrom(s => s.AverageRating.ToString("0.0", CultureInfo.InvariantCulture)))
            .ForMember(d => d.Bars, o => o.MapFrom(s => StarBars(s)))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Reviews));

        CreateMap<ReviewDto, ReviewItemViewModel>()
            .ForMember(d => d.DateText, o => o.MapFrom(s => s.CreatedAt.ToString("d MMM yyyy", CultureInfo.InvariantCulture)))
            .ForMember(d => d.DateIso, o => o.MapFrom(s => s.CreatedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));

        CreateMap<ProductReviewFormViewModel, CreateReviewDto>()
            .ForMember(d => d.ReviewerName, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.ReviewerEmail, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Email) ? null : s.Email.Trim()));
    }

    /// <summary>Same rule as the purchase panel's starting variant: default if in stock, else first in stock, else first.</summary>
    private static string DefaultSku(ProductDetailDto s) =>
        (s.Variants.FirstOrDefault(v => v.IsDefault && v.StockQuantity > 0)
         ?? s.Variants.FirstOrDefault(v => v.StockQuantity > 0)
         ?? s.Variants.FirstOrDefault())?.Sku ?? s.Sku;

    private static bool ShowsSizeGuide(ProductDetailDto s) =>
        s.Options.Any(o => o.Name.Equals("Size", StringComparison.OrdinalIgnoreCase))
        && ClothingCategorySlugs.Contains(s.ParentCategorySlug ?? s.CategorySlug);

    private static string MetaDescription(ProductDetailDto s)
    {
        if (!string.IsNullOrWhiteSpace(s.MetaDescription)) return s.MetaDescription;
        if (!string.IsNullOrWhiteSpace(s.ShortDescription)) return s.ShortDescription;
        return $"{s.Name} from Bin Rahat. {MoneyFormatter.Format(s.Price)}, cash on delivery across Pakistan.";
    }

    private static List<BreadcrumbItemViewModel> Breadcrumbs(ProductDetailDto s)
    {
        var crumbs = new List<BreadcrumbItemViewModel>
        {
            new() { Name = "Home", Url = "/" },
            new() { Name = "Shop", Url = "/shop" }
        };
        if (s.ParentCategoryName is not null && s.ParentCategorySlug is not null)
            crumbs.Add(new() { Name = s.ParentCategoryName, Url = "/shop/" + s.ParentCategorySlug });
        if (!string.IsNullOrEmpty(s.CategorySlug))
            crumbs.Add(new() { Name = s.CategoryName, Url = "/shop/" + s.CategorySlug });
        crumbs.Add(new() { Name = s.Name });
        return crumbs;
    }

    private static List<SpecificationRowViewModel> Specifications(ProductDetailDto s)
    {
        var rows = new List<SpecificationRowViewModel> { new() { Label = "SKU", Value = s.Sku } };
        rows.Add(new() { Label = "Category", Value = s.ParentCategoryName is null ? s.CategoryName : $"{s.ParentCategoryName} / {s.CategoryName}" });
        if (!string.IsNullOrWhiteSpace(s.BrandName)) rows.Add(new() { Label = "Brand", Value = s.BrandName });
        foreach (var option in s.Options.Where(o => o.Values.Count > 0))
        {
            var label = ProductRepository.ColourOptionNames.Contains(option.Name) ? "Colours" : option.Name == "Size" ? "Sizes" : option.Name;
            rows.Add(new() { Label = label, Value = string.Join(", ", option.Values.Select(v => v.Value)) });
        }
        return rows;
    }

    private static List<StarBarViewModel> StarBars(ReviewSummaryDto s) =>
        Enumerable.Range(1, 5).Reverse().Select(star =>
        {
            var count = s.StarCounts.Length >= star ? s.StarCounts[star - 1] : 0;
            return new StarBarViewModel
            {
                Stars = star,
                Count = count,
                Percent = s.TotalCount == 0 ? 0 : (int)Math.Round(count * 100m / s.TotalCount, MidpointRounding.AwayFromZero)
            };
        }).ToList();
}
