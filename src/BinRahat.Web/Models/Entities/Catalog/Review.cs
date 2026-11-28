using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Entities.Identity;

namespace BinRahat.Web.Models.Entities.Catalog;

public class Review : BaseEntity
{
    public int ProductId { get; set; }
    public string? UserId { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public string? ReviewerEmail { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public bool IsVerifiedPurchase { get; set; }

    public Product Product { get; set; } = null!;
    public ApplicationUser? User { get; set; }
}
