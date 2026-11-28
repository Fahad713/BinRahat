using BinRahat.Web.Models.Entities.Content;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="HeroSlide"/>.</summary>
public interface IHeroSlideRepository : IGenericRepository<HeroSlide>
{
    /// <summary>Active rows, in sort order.</summary>
    Task<IReadOnlyList<HeroSlide>> GetForHomeAsync(CancellationToken ct = default);
}
