using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.DiscountCode;

public class DiscountCodeAdminDto : DiscountCodeEditDto, IAuditedDto
{
    public int Id { get; set; }
    public int UsedCount { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>The discount code form. Dates are UTC here (the form shows Pakistan time).</summary>
public class DiscountCodeEditDto
{
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DiscountType Type { get; set; }
    public decimal Value { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public decimal? MaximumDiscountAmount { get; set; }
    public int? UsageLimit { get; set; }
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
}
