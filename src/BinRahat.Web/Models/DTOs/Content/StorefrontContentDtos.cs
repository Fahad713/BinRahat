using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Content;

/// <summary>An editable page (About, Shipping, Returns, Privacy, Terms…).</summary>
public class ContentPageDto
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public ContentPageType PageType { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>A link to a page (footer and "other policies" lists).</summary>
public class ContentPageLinkDto
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}

public class FaqGroupDto
{
    public string Name { get; set; } = string.Empty;
    public List<FaqEntryDto> Items { get; set; } = [];
}

public class FaqEntryDto
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}

public class BlogCategoryLinkDto
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int PostCount { get; set; }
}

/// <summary>A journal post in a list.</summary>
public class BlogPostSummaryDto
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Excerpt { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public string? AuthorName { get; set; }
    public string? CategoryName { get; set; }
    public string? CategorySlug { get; set; }
    public DateTime PublishedAt { get; set; }
}

/// <summary>One journal post with its search text.</summary>
public class BlogPostDto : BlogPostSummaryDto
{
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>The contact form.</summary>
public class ContactMessageDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Subject { get; set; }
    public string Message { get; set; } = string.Empty;
}

/// <summary>A contact message in the admin inbox.</summary>
public class ContactMessageAdminDto : ContactMessageDto
{
    public int Id { get; set; }
    public bool IsRead { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>One address in sitemap.xml.</summary>
public record SitemapEntryDto(string Path, DateTime? LastModified, string ChangeFrequency, decimal Priority);
