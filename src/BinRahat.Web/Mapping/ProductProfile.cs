using AutoMapper;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories;

namespace BinRahat.Web.Mapping;

/// <summary>Catalogue entities → DTOs (products, reviews and homepage content).</summary>
public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductCardDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.CategorySlug, o => o.MapFrom(s => s.Category.Slug))
            .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand != null ? s.Brand.Name : null))
            .ForMember(d => d.PrimaryImageUrl, o => o.MapFrom(s => OrderedImages(s).Select(i => i.Url).FirstOrDefault()))
            .ForMember(d => d.PrimaryImageAlt, o => o.MapFrom(s => OrderedImages(s).Select(i => i.AltText).FirstOrDefault()))
            .ForMember(d => d.SecondImageUrl, o => o.MapFrom(s => OrderedImages(s).Skip(1).Select(i => i.Url).FirstOrDefault()))
            .ForMember(d => d.InStock, o => o.MapFrom(s => s.Variants.Any(v => v.IsActive && v.StockQuantity > 0)))
            .ForMember(d => d.Swatches, o => o.MapFrom(s => s.Options
                .Where(op => op.IsActive && ProductRepository.ColourOptionNames.Contains(op.Name))
                .SelectMany(op => op.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder))
                .Select(v => new SwatchDto { Name = v.Value, Hex = v.ColorHex })))
            .ForMember(d => d.IsWishlisted, o => o.Ignore());

        CreateMap<Product, ProductSuggestionDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => OrderedImages(s).Select(i => i.Url).FirstOrDefault()));

        CreateMap<Product, ProductDetailDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.CategorySlug, o => o.MapFrom(s => s.Category.Slug))
            .ForMember(d => d.ParentCategoryName, o => o.MapFrom(s => s.Category.ParentCategory != null ? s.Category.ParentCategory.Name : null))
            .ForMember(d => d.ParentCategorySlug, o => o.MapFrom(s => s.Category.ParentCategory != null ? s.Category.ParentCategory.Slug : null))
            .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand != null ? s.Brand.Name : null))
            .ForMember(d => d.BrandSlug, o => o.MapFrom(s => s.Brand != null ? s.Brand.Slug : null))
            .ForMember(d => d.Images, o => o.MapFrom(s => OrderedImages(s)))
            .ForMember(d => d.Options, o => o.MapFrom(s => s.Options.Where(op => op.IsActive).OrderBy(op => op.SortOrder)))
            .ForMember(d => d.Variants, o => o.MapFrom(s => s.Variants.Where(v => v.IsActive)))
            .ForMember(d => d.IsWishlisted, o => o.Ignore())
            .AfterMap((src, dest) =>
            {
                // A variant without its own price sells at the product price and shows the product's "was" price.
                foreach (var variant in dest.Variants.Where(v => v.Price <= 0))
                {
                    variant.Price = src.Price;
                    variant.CompareAtPrice ??= src.CompareAtPrice;
                }
            });

        CreateMap<ProductImage, ProductImageDto>();
        CreateMap<ProductOption, ProductOptionDto>()
            .ForMember(d => d.Values, o => o.MapFrom(s => s.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder)));
        CreateMap<ProductOptionValue, ProductOptionValueDto>();
        CreateMap<ProductVariant, ProductVariantDto>()
            .ForMember(d => d.Price, o => o.MapFrom(s => s.Price ?? 0m))  // 0 = use the product price (filled in by the product map)
            .ForMember(d => d.OptionValueIds, o => o.MapFrom(s => s.OptionValues.Where(v => v.IsActive).Select(v => v.ProductOptionValueId)));

        // Reviews
        CreateMap<Review, ReviewDto>();
        CreateMap<CreateReviewDto, Review>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.UserId, o => o.Ignore())
            .ForMember(d => d.IsApproved, o => o.Ignore())
            .ForMember(d => d.IsVerifiedPurchase, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore());

        // Homepage content
        CreateMap<HeroSlide, HeroSlideDto>();
        CreateMap<Testimonial, TestimonialDto>();
        CreateMap<Brand, BrandDto>();
    }

    private static IEnumerable<ProductImage> OrderedImages(Product product) =>
        product.Images.Where(i => i.IsActive).OrderByDescending(i => i.IsPrimary).ThenBy(i => i.SortOrder);
}
