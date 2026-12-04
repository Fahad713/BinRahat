namespace BinRahat.Web.Models.DTOs.Category;

/// <summary>A category in the admin tree: the category plus its place in the tree and how many products it holds.</summary>
public class CategoryAdminDto
{
    public CategoryDto Category { get; set; } = new();
    public string? ParentName { get; set; }
    /// <summary>0 for top level, 1 for a sub-category.</summary>
    public int Depth { get; set; }
    public int ProductCount { get; set; }
}
