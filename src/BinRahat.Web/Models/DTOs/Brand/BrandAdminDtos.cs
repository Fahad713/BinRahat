using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Models.DTOs.Brand;

/// <summary>A brand as the admin sees it.</summary>
public class BrandAdminDto : IAuditedDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool ShowOnHome { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>The brand form.</summary>
public class BrandEditDto
{
    public string Name { get; set; } = string.Empty;
    /// <summary>Generated from the name when empty.</summary>
    public string? Slug { get; set; }
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool ShowOnHome { get; set; }
}
