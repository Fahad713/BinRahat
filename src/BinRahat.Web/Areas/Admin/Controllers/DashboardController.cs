using AutoMapper;
using BinRahat.Web.Models.ViewModels.Admin;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>The admin home: today's sales, what needs doing, the last 14 days, recent orders and stock alerts.</summary>
public class DashboardController(
    IAdminDashboardService dashboard,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IMapper mapper) : AdminControllerBase
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = mapper.Map<AdminDashboardViewModel>(await dashboard.GetAsync(ct));
        model.AdminName = (currentUser.FullName ?? currentUser.Email ?? "there").Split(' ')[0];
        model.TodayText = DateDisplay.ToPakistan(clock.GetUtcNow().UtcDateTime).ToString("dddd d MMMM", System.Globalization.CultureInfo.InvariantCulture);
        model.CanEditCatalog = currentUser.IsInRole(AppRoles.Admin) || currentUser.IsInRole(AppRoles.Manager);
        return View(model);
    }
}
