using BinRahat.Web.Models.Entities.Catalog;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="Review"/>.</summary>
public interface IReviewRepository : IGenericRepository<Review>
{
    /// <summary>Approved reviews of a product, newest first.</summary>
    Task<IReadOnlyList<Review>> GetApprovedForProductAsync(int productId, int take, CancellationToken ct = default);

    /// <summary>How many approved reviews have each star rating (1 to 5).</summary>
    Task<Dictionary<int, int>> GetStarCountsAsync(int productId, CancellationToken ct = default);
}
