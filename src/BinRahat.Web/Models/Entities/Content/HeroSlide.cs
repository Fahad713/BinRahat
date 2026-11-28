using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Content;

/// <summary>A homepage hero slide. The first heading line is filled, the second is drawn outlined.</summary>
public class HeroSlide : BaseEntity
{
    public string Eyebrow { get; set; } = string.Empty;
    public string HeadingFilled { get; set; } = string.Empty;
    public string HeadingOutlined { get; set; } = string.Empty;
    public string? Body { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? MobileImageUrl { get; set; }
    public string? ImageAlt { get; set; }
    public string ButtonText { get; set; } = "Shop now";
    public string ButtonUrl { get; set; } = "/shop";
    public int SortOrder { get; set; }
}
