using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.ViewModels.Admin.Content;

// ---------- Homepage slides ----------
public class SlideFormViewModel
{
    [StringLength(80)]
    [Display(Name = "Small line above the heading", Order = 1, Prompt = "New season")]
    public string Eyebrow { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the first heading line.")]
    [StringLength(80)]
    [Display(Name = "Heading, line 1 (filled)", Order = 2, Prompt = "Timeless")]
    public string HeadingFilled { get; set; } = string.Empty;

    [StringLength(80)]
    [Display(Name = "Heading, line 2 (outlined)", Order = 3, Prompt = "Craft")]
    public string HeadingOutlined { get; set; } = string.Empty;

    [DataType(DataType.MultilineText)]
    [StringLength(400)]
    [Display(Name = "Short text", Order = 4)]
    public string? Body { get; set; }

    [Required(ErrorMessage = "Add the slide image.")]
    [UIHint("Image")]
    [StringLength(500)]
    [Display(Name = "Image (wide, about 1920 × 1000)", Order = 5, GroupName = "Images")]
    public string ImageUrl { get; set; } = string.Empty;

    [UIHint("Image")]
    [StringLength(500)]
    [Display(Name = "Phone image (tall, optional)", Order = 6, GroupName = "Images")]
    public string? MobileImageUrl { get; set; }

    [StringLength(200)]
    [Display(Name = "Image description", Order = 7, GroupName = "Images", Description = "Read out by screen readers.")]
    public string? ImageAlt { get; set; }

    [Required]
    [StringLength(40)]
    [Display(Name = "Button text", Order = 8, GroupName = "Button")]
    public string ButtonText { get; set; } = "Shop now";

    [Required]
    [StringLength(300)]
    [Display(Name = "Button link", Order = 9, GroupName = "Button", Prompt = "/shop/watches")]
    public string ButtonUrl { get; set; } = "/shop";

    [Range(0, 9999)]
    [Display(Name = "Sort order", Order = 10, GroupName = "Button", Description = "Lower numbers show first.")]
    public int SortOrder { get; set; }
}

public class SlideRowViewModel
{
    public int Id { get; set; }
    public string Heading { get; set; } = string.Empty;
    public string Eyebrow { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}

// ---------- Testimonials ----------
public class TestimonialFormViewModel
{
    [Required(ErrorMessage = "Enter the customer's name.")]
    [StringLength(120)]
    [Display(Name = "Customer name", Order = 1)]
    public string CustomerName { get; set; } = string.Empty;

    [StringLength(80)]
    [Display(Name = "City", Order = 2, Prompt = "Lahore")]
    public string? Location { get; set; }

    [Range(1, 5, ErrorMessage = "Choose 1 to 5 stars.")]
    [Display(Name = "Stars (1 to 5)", Order = 3)]
    public int Rating { get; set; } = 5;

    [Range(0, 9999)]
    [Display(Name = "Sort order", Order = 4)]
    public int SortOrder { get; set; }

    [Required(ErrorMessage = "Enter what the customer said.")]
    [DataType(DataType.MultilineText)]
    [StringLength(1000)]
    [Display(Name = "What they said", Order = 5)]
    public string Quote { get; set; } = string.Empty;

    [UIHint("Image")]
    [StringLength(500)]
    [Display(Name = "Photo (optional)", Order = 6)]
    public string? PhotoUrl { get; set; }
}

public class TestimonialRowViewModel
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string Quote { get; set; } = string.Empty;
    public string Stars { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}

// ---------- Blog ----------
public class BlogCategoryFormViewModel
{
    [Required(ErrorMessage = "Enter a name.")]
    [StringLength(100)]
    [Display(Name = "Name", Order = 1)]
    public string Name { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Link name", Order = 2, Description = "Leave empty to make it from the name.")]
    public string? Slug { get; set; }

    [Range(0, 9999)]
    [Display(Name = "Sort order", Order = 3)]
    public int SortOrder { get; set; }
}

public class BlogCategoryRowViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}

public class BlogPostFormViewModel
{
    [Required(ErrorMessage = "Enter a title.")]
    [StringLength(200)]
    [Display(Name = "Title", Order = 1)]
    public string Title { get; set; } = string.Empty;

    [UIHint("Select")]
    [Display(Name = "Category", Order = 2)]
    public int? BlogCategoryId { get; set; }

    [StringLength(220)]
    [Display(Name = "Link name", Order = 3, Description = "Leave empty to make it from the title.")]
    public string? Slug { get; set; }

    [StringLength(120)]
    [Display(Name = "Author", Order = 4, Prompt = "Bin Rahat")]
    public string? AuthorName { get; set; }

    [DataType(DataType.MultilineText)]
    [StringLength(500)]
    [Display(Name = "Summary", Order = 5, Description = "Shown on the blog list and in search results.")]
    public string? Excerpt { get; set; }

    [UIHint("Image")]
    [StringLength(500)]
    [Display(Name = "Cover image", Order = 6)]
    public string? CoverImageUrl { get; set; }

    [UIHint("Html")]
    [Display(Name = "Post", Order = 7)]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "Published (visible on the blog)", Order = 8, GroupName = "Publishing")]
    public bool IsPublished { get; set; }

    [Display(Name = "Publish date (Pakistan time)", Order = 9, GroupName = "Publishing", Description = "Leave empty to use the moment you publish.")]
    public DateTime? PublishedAt { get; set; }

    [StringLength(160)]
    [Display(Name = "Search title", Order = 10, GroupName = "Search engines", Description = "Leave empty to use the post title.")]
    public string? MetaTitle { get; set; }

    [DataType(DataType.MultilineText)]
    [StringLength(320)]
    [Display(Name = "Search description", Order = 11, GroupName = "Search engines")]
    public string? MetaDescription { get; set; }
}

public class BlogPostRowViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public string? CategoryName { get; set; }
    public bool IsPublished { get; set; }
    public string? PublishedText { get; set; }
    public bool IsActive { get; set; }
}

// ---------- Pages ----------
public class PageFormViewModel
{
    [Required(ErrorMessage = "Enter a title.")]
    [StringLength(200)]
    [Display(Name = "Title", Order = 1)]
    public string Title { get; set; } = string.Empty;

    [StringLength(220)]
    [Display(Name = "Link name", Order = 2, Description = "The page opens at /pages/{link name}. Leave empty to make it from the title.")]
    public string? Slug { get; set; }

    [UIHint("Enum")]
    [Display(Name = "Kind of page", Order = 3, Description = "Policies are listed together in the footer.")]
    public ContentPageType PageType { get; set; }

    [Required(ErrorMessage = "Write the page text.")]
    [UIHint("Html")]
    [Display(Name = "Page text", Order = 4)]
    public string Content { get; set; } = string.Empty;

    [StringLength(160)]
    [Display(Name = "Search title", Order = 5, GroupName = "Search engines")]
    public string? MetaTitle { get; set; }

    [DataType(DataType.MultilineText)]
    [StringLength(320)]
    [Display(Name = "Search description", Order = 6, GroupName = "Search engines")]
    public string? MetaDescription { get; set; }
}

public class PageRowViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string PageTypeText { get; set; } = string.Empty;
    public string? UpdatedText { get; set; }
    public bool IsActive { get; set; }
}

// ---------- FAQ ----------
public class FaqFormViewModel
{
    [Required(ErrorMessage = "Enter a group, e.g. Delivery.")]
    [StringLength(80)]
    [Display(Name = "Group", Order = 1, Prompt = "Delivery", Description = "Questions are shown together by group.")]
    public string GroupName { get; set; } = "General";

    [Range(0, 9999)]
    [Display(Name = "Sort order", Order = 2)]
    public int SortOrder { get; set; }

    [Required(ErrorMessage = "Enter the question.")]
    [StringLength(300)]
    [UIHint("Wide")]
    [Display(Name = "Question", Order = 3)]
    public string Question { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the answer.")]
    [DataType(DataType.MultilineText)]
    [StringLength(4000)]
    [Display(Name = "Answer", Order = 4)]
    public string Answer { get; set; } = string.Empty;
}

public class FaqRowViewModel
{
    public int Id { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}

// ---------- Contact messages ----------
public class MessageRowViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Subject { get; set; }
    public string Message { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public bool IsActive { get; set; }
    /// <summary>mailto: link with the subject filled in.</summary>
    public string ReplyHref { get; set; } = string.Empty;
}
