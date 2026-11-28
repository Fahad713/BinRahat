using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Catalog;

public class ReviewService(
    IReviewRepository reviews,
    IProductRepository products,
    ICurrentUserService currentUser,
    IMapper mapper) : IReviewService
{
    public async Task<ReviewSummaryDto> GetSummaryAsync(int productId, int take = 10, CancellationToken ct = default)
    {
        var counts = await reviews.GetStarCountsAsync(productId, ct);
        var list = await reviews.GetApprovedForProductAsync(productId, Math.Clamp(take, 1, 50), ct);

        var summary = new ReviewSummaryDto
        {
            ProductId = productId,
            TotalCount = counts.Values.Sum(),
            Reviews = mapper.Map<List<ReviewDto>>(list)
        };
        for (var star = 1; star <= 5; star++) summary.StarCounts[star - 1] = counts.GetValueOrDefault(star);
        summary.AverageRating = summary.TotalCount == 0
            ? 0
            : Math.Round(counts.Sum(c => (decimal)c.Key * c.Value) / summary.TotalCount, 1);
        return summary;
    }

    public async Task<ServiceResult> CreateAsync(CreateReviewDto dto, CancellationToken ct = default)
    {
        if (dto.Rating is < 1 or > 5) return ServiceResult.Failure("Choose a rating from 1 to 5 stars.");
        if (string.IsNullOrWhiteSpace(dto.ReviewerName)) return ServiceResult.Failure("Enter your name.");
        if (string.IsNullOrWhiteSpace(dto.Body) || dto.Body.Trim().Length < 10) return ServiceResult.Failure("Write a few words about the product.");
        if (!await products.ExistsAsync(p => p.Id == dto.ProductId && p.IsPublished, ct: ct)) return ServiceResult.Failure("Product not found.");

        var review = mapper.Map<Review>(dto);
        review.ReviewerName = review.ReviewerName.Trim();
        review.Body = review.Body.Trim();
        review.Title = string.IsNullOrWhiteSpace(review.Title) ? null : review.Title.Trim();
        review.UserId = currentUser.IsAuthenticated ? currentUser.UserId : null;
        review.IsApproved = false; // The store approves reviews before they appear (admin, phase 5).
        await reviews.PostAsync(review, ct);
        return ServiceResult.Success();
    }
}
