using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Review;

namespace BinRahat.Web.Services.Interfaces;

public interface IReviewService
{
    /// <summary>Approved reviews with the average and star breakdown.</summary>
    Task<ReviewSummaryDto> GetSummaryAsync(int productId, int take = 10, CancellationToken ct = default);

    /// <summary>Saves a customer review. It stays hidden until the store approves it.</summary>
    Task<ServiceResult> CreateAsync(CreateReviewDto dto, CancellationToken ct = default);
}
