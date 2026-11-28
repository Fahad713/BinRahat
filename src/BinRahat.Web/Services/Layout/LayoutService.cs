using AutoMapper;
using BinRahat.Web.Models.ViewModels.Shared;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Layout;

public class LayoutService(
    IStoreSettingService storeSettings,
    ICategoryService categories,
    IPaymentService payments,
    ICurrentUserService currentUser,
    IMapper mapper) : ILayoutService
{
    public async Task<SiteHeaderViewModel> GetHeaderAsync(CancellationToken ct = default)
    {
        var info = await storeSettings.GetStoreInfoAsync(ct);
        var menu = await categories.GetMenuAsync(ct);

        var header = mapper.Map<SiteHeaderViewModel>(info);
        header.ShopMenu = mapper.Map<List<MenuCategoryViewModel>>(menu);
        header.IsSignedIn = currentUser.IsAuthenticated;
        header.IsAdmin = currentUser.IsInRole(AppRoles.Admin);
        header.UserFirstName = currentUser.FullName?.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        header.CartCount = 0; // The cart arrives in phase 4.
        return header;
    }

    public async Task<SiteFooterViewModel> GetFooterAsync(CancellationToken ct = default)
    {
        var info = await storeSettings.GetStoreInfoAsync(ct);
        var menu = await categories.GetMenuAsync(ct);

        var footer = mapper.Map<SiteFooterViewModel>(info);
        footer.ShopLinks = mapper.Map<List<MenuCategoryViewModel>>(menu);
        footer.PaymentMethods = payments.GetAvailableMethods().Select(m => m.DisplayName).ToList();
        footer.Year = DateTime.UtcNow.Year;
        return footer;
    }
}
