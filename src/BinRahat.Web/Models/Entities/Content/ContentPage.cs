using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.Entities.Content;

/// <summary>Editable pages such as About, Shipping, Returns, Privacy and Terms.</summary>
public class ContentPage : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public ContentPageType PageType { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
