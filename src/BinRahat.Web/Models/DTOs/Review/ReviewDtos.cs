namespace BinRahat.Web.Models.DTOs.Review;

public class ReviewDto
{
    public int Id { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsVerifiedPurchase { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>A product's approved reviews with the average and the 5-to-1 star breakdown.</summary>
public class ReviewSummaryDto
{
    public int ProductId { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalCount { get; set; }
    /// <summary>Index 0 = 1 star ... index 4 = 5 stars.</summary>
    public int[] StarCounts { get; set; } = new int[5];
    public List<ReviewDto> Reviews { get; set; } = [];
}

/// <summary>A review sent from the product page. It is saved unapproved; the store approves it.</summary>
public class CreateReviewDto
{
    public int ProductId { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public string? ReviewerEmail { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Body { get; set; } = string.Empty;
}
