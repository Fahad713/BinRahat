namespace BinRahat.Web.Models.DTOs.Review;

public enum ReviewAdminFilter
{
    /// <summary>Waiting for approval (the default view).</summary>
    Pending,
    Approved,
    /// <summary>Removed reviews (deactivated).</summary>
    Removed,
    All
}

public class ReviewAdminQueryDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public ReviewAdminFilter Filter { get; set; } = ReviewAdminFilter.Pending;
}

/// <summary>A review as the admin sees it.</summary>
public class ReviewAdminDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSlug { get; set; } = string.Empty;
    public string ReviewerName { get; set; } = string.Empty;
    public string? ReviewerEmail { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public bool IsVerifiedPurchase { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
