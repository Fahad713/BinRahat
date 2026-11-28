namespace BinRahat.Web.Models.DTOs.Category;

/// <summary>A category in the header Shop menu, with its sub-categories.</summary>
public class CategoryMenuItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public List<CategoryMenuItemDto> SubCategories { get; set; } = [];
}
