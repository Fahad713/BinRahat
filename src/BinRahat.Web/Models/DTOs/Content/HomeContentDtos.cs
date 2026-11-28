namespace BinRahat.Web.Models.DTOs.Content;

public class HeroSlideDto
{
    public int Id { get; set; }
    public string Eyebrow { get; set; } = string.Empty;
    public string HeadingFilled { get; set; } = string.Empty;
    public string HeadingOutlined { get; set; } = string.Empty;
    public string? Body { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? MobileImageUrl { get; set; }
    public string? ImageAlt { get; set; }
    public string ButtonText { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
}

public class TestimonialDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? PhotoUrl { get; set; }
    public int Rating { get; set; }
    public string Quote { get; set; } = string.Empty;
}

public class BrandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
}
