namespace BinRahat.Web.Models.DTOs.Category;

/// <summary>
/// Partial update (Patch): only the fields that are sent (not null) are changed.
/// Leave a field null to keep its current value.
/// </summary>
public class PatchCategoryDto
{
    public string? Name { get; set; }
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? BannerImageUrl { get; set; }
    public int? ParentCategoryId { get; set; }
    public int? SortOrder { get; set; }
    public bool? ShowInMenu { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
