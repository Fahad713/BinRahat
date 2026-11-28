namespace BinRahat.Web.Models.ViewModels.Shared;

public class SiteHeaderViewModel
{
    public string? AnnouncementText { get; set; }
    public List<MenuCategoryViewModel> ShopMenu { get; set; } = [];
    public int CartCount { get; set; }
    public bool IsSignedIn { get; set; }
    public bool IsAdmin { get; set; }
    public string? UserFirstName { get; set; }
    public string? WhatsAppNumber { get; set; }
}

public class MenuCategoryViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public List<MenuCategoryViewModel> Children { get; set; } = [];
}
