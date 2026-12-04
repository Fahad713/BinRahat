using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Models.DTOs.HeroSlide;

public class HeroSlideAdminDto : HeroSlideEditDto, IAuditedDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class HeroSlideEditDto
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
