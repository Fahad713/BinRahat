using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class ReviewRepository(ApplicationDbContext context) : GenericRepository<Review>(context), IReviewRepository
{
    /// <summary>The admin list shows which product each review is about.</summary>
    protected override IQueryable<Review> ListQuery(bool includeInactive) =>
        Query(includeInactive).Include(r => r.Product);

    public async Task<IReadOnlyList<Review>> GetApprovedForProductAsync(int productId, int take, CancellationToken ct = default) =>
        await Query()
            .Where(r => r.ProductId == productId && r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .Take(take)
            .ToListAsync(ct);

    public async Task<Dictionary<int, int>> GetStarCountsAsync(int productId, CancellationToken ct = default) =>
        await Query()
            .Where(r => r.ProductId == productId && r.IsApproved)
            .GroupBy(r => r.Rating)
            .Select(g => new { Rating = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Rating, x => x.Count, ct);
}
