using AutoMapper;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BinRahat.Web.Services.Content;

public class HomeContentService(
    IHeroSlideRepository heroSlides,
    ITestimonialRepository testimonials,
    IBrandRepository brands,
    IMemoryCache cache,
    IMapper mapper) : IHomeContentService
{
    private static readonly TimeSpan CacheFor = TimeSpan.FromMinutes(10);
    public const string HeroCacheKey = "home-hero";
    public const string TestimonialsCacheKey = "home-testimonials";
    public const string BrandsCacheKey = "home-brands";

    public Task<IReadOnlyList<HeroSlideDto>> GetHeroSlidesAsync(CancellationToken ct = default) =>
        CachedAsync(HeroCacheKey, async () => mapper.Map<List<HeroSlideDto>>(await heroSlides.GetForHomeAsync(ct)));

    public Task<IReadOnlyList<TestimonialDto>> GetTestimonialsAsync(CancellationToken ct = default) =>
        CachedAsync(TestimonialsCacheKey, async () => mapper.Map<List<TestimonialDto>>(await testimonials.GetForHomeAsync(ct)));

    public Task<IReadOnlyList<BrandDto>> GetHomeBrandsAsync(CancellationToken ct = default) =>
        CachedAsync(BrandsCacheKey, async () => mapper.Map<List<BrandDto>>(await brands.GetForHomeAsync(ct)));

    private async Task<IReadOnlyList<T>> CachedAsync<T>(string key, Func<Task<List<T>>> load)
    {
        if (cache.TryGetValue(key, out List<T>? cached) && cached is not null) return cached;
        var value = await load();
        cache.Set(key, value, CacheFor);
        return value;
    }
}
