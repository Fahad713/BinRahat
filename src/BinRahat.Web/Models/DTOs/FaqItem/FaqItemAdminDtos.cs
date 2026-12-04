using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Models.DTOs.FaqItem;

public class FaqItemAdminDto : FaqItemEditDto, IAuditedDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class FaqItemEditDto
{
    public string GroupName { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
