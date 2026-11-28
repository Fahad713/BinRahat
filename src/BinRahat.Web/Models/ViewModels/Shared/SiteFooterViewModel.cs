namespace BinRahat.Web.Models.ViewModels.Shared;

public class SiteFooterViewModel
{
    public string StoreName { get; set; } = "Bin Rahat";
    public string? Tagline { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? City { get; set; }
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TikTokUrl { get; set; }
    public string? WhatsAppUrl { get; set; }
    public List<MenuCategoryViewModel> ShopLinks { get; set; } = [];
    public List<string> PaymentMethods { get; set; } = [];
    public int Year { get; set; } = DateTime.UtcNow.Year;
}
