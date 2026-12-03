using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.ViewModels.Admin.Marketing;

public class DiscountFormViewModel
{
    [Required(ErrorMessage = "Enter the code customers type.")]
    [StringLength(40, MinimumLength = 3, ErrorMessage = "Use 3 to 40 letters or numbers.")]
    [RegularExpression(@"^[A-Za-z0-9_\- ]+$", ErrorMessage = "Use only letters, numbers, - and _.")]
    [Display(Name = "Code", Order = 1, Prompt = "EID20", Description = "Saved in capitals. Customers can type it in any case.")]
    public string Code { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Note (only you see this)", Order = 2, Prompt = "Eid campaign on Instagram")]
    public string? Description { get; set; }

    [UIHint("Enum")]
    [Display(Name = "Takes off", Order = 3)]
    public DiscountType Type { get; set; }

    [Required(ErrorMessage = "Enter how much the code takes off.")]
    [Range(0.01, 10000000, ErrorMessage = "Enter how much the code takes off.")]
    [Display(Name = "Amount", Order = 4, Description = "A percentage (e.g. 10) or rupees (e.g. 500).")]
    public decimal Value { get; set; }

    [Range(0, 100000000)]
    [Display(Name = "Minimum order (Rs)", Order = 5, GroupName = "Limits", Description = "Leave empty for no minimum.")]
    public decimal? MinimumOrderAmount { get; set; }

    [Range(0, 100000000)]
    [Display(Name = "Most it can take off (Rs)", Order = 6, GroupName = "Limits", Description = "Useful for percentage codes. Empty = no cap.")]
    public decimal? MaximumDiscountAmount { get; set; }

    [Range(1, 1000000, ErrorMessage = "Use 1 or more (leave empty for no limit).")]
    [Display(Name = "Total uses allowed", Order = 7, GroupName = "Limits", Description = "Empty = unlimited.")]
    public int? UsageLimit { get; set; }

    [Display(Name = "Starts (Pakistan time)", Order = 8, GroupName = "Dates", Description = "Empty = works straight away.")]
    public DateTime? StartsAt { get; set; }

    [Display(Name = "Ends (Pakistan time)", Order = 9, GroupName = "Dates", Description = "Empty = never expires.")]
    public DateTime? EndsAt { get; set; }
}

public class DiscountRowViewModel
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ValueText { get; set; } = string.Empty;
    public string UsageText { get; set; } = string.Empty;
    public string DatesText { get; set; } = string.Empty;
    public string StateText { get; set; } = string.Empty;
    public string StateTone { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

// ---------- Reviews ----------
public class ReviewListQueryViewModel
{
    public int Page { get; set; } = 1;
    public string? Q { get; set; }
    public BinRahat.Web.Models.DTOs.Review.ReviewAdminFilter Filter { get; set; } = BinRahat.Web.Models.DTOs.Review.ReviewAdminFilter.Pending;
}

public class ReviewRowViewModel
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductUrl { get; set; } = string.Empty;
    public string ReviewerName { get; set; } = string.Empty;
    public string? ReviewerEmail { get; set; }
    public string Stars { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Body { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public bool IsVerifiedPurchase { get; set; }
    public bool IsActive { get; set; }
}

public class ReviewListViewModel
{
    public Common.AdminListViewModel<ReviewRowViewModel> List { get; set; } = new();
    public int PendingCount { get; set; }
    public BinRahat.Web.Models.DTOs.Review.ReviewAdminFilter Filter { get; set; }
    /// <summary>Where to come back to after approving (keeps the filter and page).</summary>
    public string ReturnUrl { get; set; } = string.Empty;
}

// ---------- Subscribers ----------
public class SubscriberRowViewModel
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string JoinedText { get; set; } = string.Empty;
    public string? UnsubscribedText { get; set; }
    public bool IsActive { get; set; }
}
