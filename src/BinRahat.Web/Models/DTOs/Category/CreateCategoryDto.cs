namespace BinRahat.Web.Models.DTOs.Category;

public class CreateCategoryDto
{
    public string Name { get; set; } = string.Empty;
    /// <summary>Optional; generated from the name when empty.</summary>
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? BannerImageUrl { get; set; }
    public int? ParentCategoryId { get; set; }
    public int SortOrder { get; set; }
    public bool ShowInMenu { get; set; } = true;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
