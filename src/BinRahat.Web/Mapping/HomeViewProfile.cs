using AutoMapper;
using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.ViewModels.Home;

namespace BinRahat.Web.Mapping;

/// <summary>Homepage content DTOs → homepage ViewModels.</summary>
public class HomeViewProfile : Profile
{
    public HomeViewProfile()
    {
        CreateMap<HeroSlideDto, HeroSlideViewModel>()
            .ForMember(d => d.ImageAlt, o => o.MapFrom(s => s.ImageAlt ?? string.Empty))
            .ForMember(d => d.ButtonUrl, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.ButtonUrl) ? "/shop" : s.ButtonUrl));

        CreateMap<CategoryDto, HomeCategoryTileViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => CategoryUrl(s.Slug)))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.ImageUrl ?? CatalogViewProfile.PlaceholderImage));

        CreateMap<TestimonialDto, TestimonialViewModel>()
            .ForMember(d => d.Name, o => o.MapFrom(s => s.CustomerName))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Location))
            .ForMember(d => d.Rating, o => o.MapFrom(s => (decimal)Math.Clamp(s.Rating, 0, 5)))
            .ForMember(d => d.Initial, o => o.MapFrom(s => s.CustomerName.Length > 0 ? s.CustomerName.Substring(0, 1).ToUpper() : "?"));

        CreateMap<BrandDto, HomeBrandViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => BrandUrl(s.Slug)));
    }

    public static string CategoryUrl(string slug) => "/shop/" + slug;
    public static string BrandUrl(string slug) => "/shop?brand=" + Uri.EscapeDataString(slug);
}
