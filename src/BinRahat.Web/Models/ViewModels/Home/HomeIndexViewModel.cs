using BinRahat.Web.Models.ViewModels.Catalog;

namespace BinRahat.Web.Models.ViewModels.Home;

/// <summary>Everything the homepage shows, section by section.</summary>
public class HomeIndexViewModel
{
    public List<HeroSlideViewModel> Slides { get; set; } = [];
    public List<HomeProductTabViewModel> Tabs { get; set; } = [];
    public List<HomeCategoryTileViewModel> Categories { get; set; } = [];
    public List<TestimonialViewModel> Testimonials { get; set; } = [];
    public List<HomeBrandViewModel> Brands { get; set; } = [];
}

/// <summary>One tab of the "Featured pieces" section (new arrivals, best sellers, on sale).</summary>
public class HomeProductTabViewModel
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public List<ProductCardViewModel> Products { get; set; } = [];
}

public class HeroSlideViewModel
{
    public string Eyebrow { get; set; } = string.Empty;
    public string HeadingFilled { get; set; } = string.Empty;
    public string HeadingOutlined { get; set; } = string.Empty;
    public string? Body { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? MobileImageUrl { get; set; }
    public string ImageAlt { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
}

public class HomeCategoryTileViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class TestimonialViewModel
{
    public string Name { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? PhotoUrl { get; set; }
    public decimal Rating { get; set; }
    public string Quote { get; set; } = string.Empty;
    /// <summary>First letter of the name, shown when there is no photo.</summary>
    public string Initial { get; set; } = string.Empty;
}

public class HomeBrandViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
}
