using BinRahat.Web.Models.DTOs.Content;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Homepage content managed in the admin: hero slides, testimonials and brands (cached).</summary>
public interface IHomeContentService
{
    Task<IReadOnlyList<HeroSlideDto>> GetHeroSlidesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TestimonialDto>> GetTestimonialsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<BrandDto>> GetHomeBrandsAsync(CancellationToken ct = default);
}
