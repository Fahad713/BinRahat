using BinRahat.Web.Models.Entities.Content;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="ContentPage"/>.</summary>
public interface IContentPageRepository : IGenericRepository<ContentPage>
{
    Task<ContentPage?> GetBySlugAsync(string slug, CancellationToken ct = default);
}
