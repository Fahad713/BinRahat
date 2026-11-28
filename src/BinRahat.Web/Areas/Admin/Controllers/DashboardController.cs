using BinRahat.Web.Models.ViewModels.Admin;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
public class DashboardController(
    ICategoryService categoryService,
    INewsletterService newsletterService,
    IPaymentService paymentService,
    ICurrentUserService currentUser) : Controller
{
    /// <summary>Placeholder dashboard; the full admin panel is built in phase 5.</summary>
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = new AdminDashboardViewModel
        {
            AdminName = currentUser.FullName ?? currentUser.Email ?? "Admin",
            CategoryCount = (await categoryService.GetAllAsync(ct: ct)).Count,
            SubscriberCount = await newsletterService.CountActiveAsync(ct),
            PaymentMethods = paymentService.GetAvailableMethods()
                .Select(m => m.IsSandbox ? $"{m.DisplayName} (sandbox)" : m.DisplayName).ToList()
        };
        return View(model);
    }
}
