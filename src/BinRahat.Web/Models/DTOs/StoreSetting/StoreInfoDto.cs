namespace BinRahat.Web.Models.DTOs.StoreSetting;

/// <summary>Store-wide details shown in the header and footer (from the StoreSettings table).</summary>
public class StoreInfoDto
{
    public string StoreName { get; set; } = "Bin Rahat";
    public string? AnnouncementText { get; set; }
    public string? FooterTagline { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactWhatsApp { get; set; }
    public string? ContactCity { get; set; }
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TikTokUrl { get; set; }
    public decimal ShippingFlatFee { get; set; }
    public decimal? ShippingFreeAbove { get; set; }
}
