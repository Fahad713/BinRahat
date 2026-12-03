using System.Linq.Expressions;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Admin.Marketing;

/// <inheritdoc cref="IReviewAdminService"/>
public class ReviewAdminService(IReviewRepository reviews, IProductRepository products, IMapper mapper) : IReviewAdminService
{
    public async Task<PagedResultDto<ReviewAdminDto>> GetPageAsync(ReviewAdminQueryDto query, CancellationToken ct = default)
    {
        var filters = new List<Expression<Func<Review, bool>>>();
        switch (query.Filter)
        {
            case ReviewAdminFilter.Pending: filters.Add(r => r.IsActive && !r.IsApproved); break;
            case ReviewAdminFilter.Approved: filters.Add(r => r.IsActive && r.IsApproved); break;
            case ReviewAdminFilter.Removed: filters.Add(r => !r.IsActive); break;
        }
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            filters.Add(r => r.ReviewerName.Contains(term) || r.Body.Contains(term) || r.Product.Name.Contains(term));
        }

        var page = Math.Max(1, query.Page);
        var (items, total) = await reviews.GetPageAsync(page, query.PageSize, filters, q => q.OrderByDescending(r => r.CreatedAt), includeInactive: true, ct);
        return new PagedResultDto<ReviewAdminDto>
        {
            Items = mapper.Map<List<ReviewAdminDto>>(items),
            Page = page,
            PageSize = query.PageSize,
            TotalCount = total
        };
    }

    public Task<int> CountPendingAsync(CancellationToken ct = default) => reviews.CountAsync(r => !r.IsApproved, ct: ct);

    public Task<ServiceResult> ApproveAsync(int id, CancellationToken ct = default) => ChangeAsync(id, r => { r.IsApproved = true; r.IsActive = true; }, ct);
    public Task<ServiceResult> HideAsync(int id, CancellationToken ct = default) => ChangeAsync(id, r => r.IsApproved = false, ct);
    public Task<ServiceResult> RemoveAsync(int id, CancellationToken ct = default) => ChangeAsync(id, r => r.IsActive = false, ct);
    public Task<ServiceResult> RestoreAsync(int id, CancellationToken ct = default) => ChangeAsync(id, r => r.IsActive = true, ct);

    private async Task<ServiceResult> ChangeAsync(int id, Action<Review> change, CancellationToken ct)
    {
        var review = await reviews.PatchAsync(id, change, ct);
        if (review is null) return ServiceResult.Failure("Review not found.");
        await products.UpdateRatingAsync(review.ProductId, ct);
        return ServiceResult.Success();
    }
}
