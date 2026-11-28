using BinRahat.Web.Models.Entities.Catalog;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="Brand"/>.</summary>
public interface IBrandRepository : IGenericRepository<Brand>
{
    /// <summary>Brands marked to show on the homepage, in sort order.</summary>
    Task<IReadOnlyList<Brand>> GetForHomeAsync(CancellationToken ct = default);
}
