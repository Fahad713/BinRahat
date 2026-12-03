using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.ContentPage;

public class ContentPageAdminDto : ContentPageEditDto, IAuditedDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class ContentPageEditDto
{
    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string Content { get; set; } = string.Empty;
    public ContentPageType PageType { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
