using AutoMapper;
using BinRahat.Web.Models.DTOs.Settings;
using BinRahat.Web.Models.ViewModels.Admin.Settings;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Store, shipping, payment, email and SMS settings. Admins only.</summary>
[Authorize(Roles = AppRoles.Admin)]
[Route("admin/settings")]
public class SettingsController(IStoreSettingService store, IIntegrationSettingsService integrations, IMapper mapper) : AdminControllerBase
{
    // ---------- Store and shipping ----------
    [HttpGet("store")]
    public async Task<IActionResult> Store(CancellationToken ct) =>
        StorePage(mapper.Map<StoreSettingsFormViewModel>(await store.GetStoreInfoAsync(ct)));

    [HttpPost("store")]
    public async Task<IActionResult> Store([Bind(Prefix = "Form")] StoreSettingsFormViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await store.SaveStoreSettingsAsync(mapper.Map<StoreSettingsEditDto>(form), ct);
            if (result.Succeeded)
            {
                Toast("Store settings saved. The shop shows them straight away.");
                return Redirect("/admin/settings/store");
            }
            AddErrors(result);
        }
        return StorePage(form);
    }

    // ---------- Payments, email and SMS ----------
    [HttpGet("{section:regex(^(payments|messages)$)}")]
    public async Task<IActionResult> Integrations(string section, CancellationToken ct)
    {
        var settings = await integrations.GetAsync(section, ct);
        return settings is null ? NotFound() : IntegrationsPage(settings);
    }

    [HttpPost("{section:regex(^(payments|messages)$)}")]
    public async Task<IActionResult> Integrations(string section, [FromForm] List<IntegrationValueViewModel> values, CancellationToken ct)
    {
        var result = await integrations.SaveAsync(section, values.GroupBy(v => v.Key).ToDictionary(g => g.Key, g => g.Last().Value), ct);
        if (result.Succeeded)
        {
            Toast("Saved. The new settings apply straight away.");
            return Redirect($"/admin/settings/{section}");
        }

        AddErrors(result);
        var settings = await integrations.GetAsync(section, ct);
        return settings is null ? NotFound() : IntegrationsPage(settings);
    }

    [HttpPost("reset")]
    public async Task<IActionResult> Reset([FromForm] string key, [FromForm] string section, CancellationToken ct)
    {
        var result = await integrations.ResetAsync(key, ct);
        Toast(result.Succeeded ? "Back to the server setting." : string.Join(" ", result.Errors));
        return Redirect(section == "messages" ? "/admin/settings/messages" : "/admin/settings/payments");
    }

    private ViewResult StorePage(StoreSettingsFormViewModel form)
    {
        ViewData["Nav"] = "SettingsStore";
        return View("Store", new SettingsPageViewModel<StoreSettingsFormViewModel>
        {
            Title = "Store and shipping",
            Intro = "Your store's name, the delivery fee, contact details and social links shown on the site.",
            ActionUrl = "/admin/settings/store",
            Form = form
        });
    }

    private ViewResult IntegrationsPage(IntegrationSettingsDto settings)
    {
        var payments = settings.Section == "payments";
        ViewData["Nav"] = payments ? "SettingsPayments" : "SettingsMessages";
        var model = mapper.Map<IntegrationSettingsViewModel>(settings);
        model.Title = payments ? "Payments" : "Email and SMS";
        model.Intro = payments
            ? "Payment methods and your merchant details. JazzCash and Easypaisa stay in sandbox (test) mode until you switch it off with live details."
            : "How the store sends order emails and text messages. Both are in test mode now: messages are written to the log instead of being sent.";
        return View("Integrations", model);
    }
}

/// <summary>The announcement bar at the top of every page.</summary>
[Authorize(Roles = AppRoles.Editors)]
[Route("admin/announcement")]
public class AnnouncementController(IStoreSettingService store) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(new AnnouncementViewModel { Text = (await store.GetStoreInfoAsync(ct)).AnnouncementText });

    [HttpPost("")]
    public async Task<IActionResult> Index(AnnouncementViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await store.SaveAnnouncementAsync(form.Text, ct);
            if (result.Succeeded)
            {
                Toast(string.IsNullOrWhiteSpace(form.Text) ? "Announcement bar hidden." : "Announcement saved.");
                return Redirect("/admin/announcement");
            }
            AddErrors(result);
        }
        return View(form);
    }
}
