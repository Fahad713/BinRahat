using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Models.DTOs.Blog;

public class BlogCategoryAdminDto : BlogCategoryEditDto, IAuditedDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class BlogCategoryEditDto
{
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public int SortOrder { get; set; }
}

public class BlogPostAdminDto : BlogPostEditDto, IAuditedDto
{
    public int Id { get; set; }
    public string? BlogCategoryName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class BlogPostEditDto
{
    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Excerpt { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public string? AuthorName { get; set; }
    public int? BlogCategoryId { get; set; }
    public bool IsPublished { get; set; }
    /// <summary>UTC. Set automatically the first time the post is published when left empty.</summary>
    public DateTime? PublishedAt { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
