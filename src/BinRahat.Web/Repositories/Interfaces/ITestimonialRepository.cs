using BinRahat.Web.Models.Entities.Content;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="Testimonial"/>.</summary>
public interface ITestimonialRepository : IGenericRepository<Testimonial>
{
    /// <summary>Active rows, in sort order.</summary>
    Task<IReadOnlyList<Testimonial>> GetForHomeAsync(CancellationToken ct = default);
}
