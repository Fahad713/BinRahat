using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.ViewModels.Shop;

namespace BinRahat.Web.Models.ViewModels.Content;

public class PageLinkViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
}

/// <summary>About, Shipping, Returns, Privacy, Terms and any other admin page.</summary>
public class ContentPageViewModel
{
    public string Title { get; set; } = string.Empty;
    /// <summary>Safe HTML of the page text.</summary>
    public string Html { get; set; } = string.Empty;
    public string? MetaTitle { get; set; }
    public string MetaDescription { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string UpdatedText { get; set; } = string.Empty;
    public bool IsPolicy { get; set; }
    public List<PageLinkViewModel> OtherPolicies { get; set; } = [];
}

public class FaqPageViewModel
{
    public List<FaqGroupViewModel> Groups { get; set; } = [];
}

public class FaqGroupViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Anchor { get; set; } = string.Empty;
    public List<FaqItemViewModel> Items { get; set; } = [];
}

public class FaqItemViewModel
{
    public string Question { get; set; } = string.Empty;
    public string AnswerHtml { get; set; } = string.Empty;
    /// <summary>Plain answer for structured data.</summary>
    public string AnswerText { get; set; } = string.Empty;
}

/// <summary>A journal post as a card.</summary>
public class JournalCardViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string ExcerptText { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public string? CategoryName { get; set; }
    public string? CategoryUrl { get; set; }
    public string DateText { get; set; } = string.Empty;
    /// <summary>yyyy-MM-dd for the &lt;time&gt; element.</summary>
    public string DateIso { get; set; } = string.Empty;
    public string ReadingText { get; set; } = string.Empty;
}

public class JournalCategoryLinkViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int Count { get; set; }
    public bool IsOn { get; set; }
}

public class JournalIndexViewModel
{
    public List<JournalCardViewModel> Posts { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public string? CategoryName { get; set; }
    public string Url { get; set; } = "/journal";
    public List<JournalCategoryLinkViewModel> Categories { get; set; } = [];
    public PagerViewModel Pager { get; set; } = new();
}

public class JournalPostViewModel : JournalCardViewModel
{
    public string Html { get; set; } = string.Empty;
    public string? AuthorName { get; set; }
    public string? MetaTitle { get; set; }
    public string MetaDescription { get; set; } = string.Empty;
    public string UpdatedIso { get; set; } = string.Empty;
    public List<JournalCardViewModel> MorePosts { get; set; } = [];
}

public class ContactPageViewModel
{
    public ContactFormViewModel Form { get; set; } = new();
    public bool Sent { get; set; }
    public string? Phone { get; set; }
    public string? PhoneHref { get; set; }
    public string? Email { get; set; }
    public string? WhatsAppUrl { get; set; }
    public string? City { get; set; }
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TikTokUrl { get; set; }
}

public class ContactFormViewModel
{
    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(120)]
    [Display(Name = "Your name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your email so we can reply.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(200)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Mobile number (optional)")]
    public string? Phone { get; set; }

    [StringLength(150)]
    [Display(Name = "Subject (optional)")]
    public string? Subject { get; set; }

    [Required(ErrorMessage = "Write your message.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "Write at least a few words (up to 4,000 characters).")]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>Hidden from people; spam bots fill it in, so a filled value means the message is dropped.</summary>
    public string? Website { get; set; }
}
