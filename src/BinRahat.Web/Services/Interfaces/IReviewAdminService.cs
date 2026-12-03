using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Review;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Review moderation. Approving, hiding or removing a review updates the product's stars.</summary>
public interface IReviewAdminService
{
    Task<PagedResultDto<ReviewAdminDto>> GetPageAsync(ReviewAdminQueryDto query, CancellationToken ct = default);
    Task<int> CountPendingAsync(CancellationToken ct = default);
    Task<ServiceResult> ApproveAsync(int id, CancellationToken ct = default);
    /// <summary>Back to "waiting": no longer shown on the product page.</summary>
    Task<ServiceResult> HideAsync(int id, CancellationToken ct = default);
    /// <summary>Removes (deactivates) the review; it can be restored.</summary>
    Task<ServiceResult> RemoveAsync(int id, CancellationToken ct = default);
    Task<ServiceResult> RestoreAsync(int id, CancellationToken ct = default);
}
