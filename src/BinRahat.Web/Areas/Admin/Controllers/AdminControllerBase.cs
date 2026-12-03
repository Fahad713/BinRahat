using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Every admin page: the Admin area, staff only. Controllers narrow the roles further where needed.</summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.AnyStaff)]
[AutoValidateAntiforgeryToken]
public abstract class AdminControllerBase : Controller
{
    /// <summary>Shows a message at the bottom of the next page.</summary>
    protected void Toast(string message) => TempData["Toast"] = message;

    /// <summary>Adds service errors to the form so they show above the fields.</summary>
    protected void AddErrors(ServiceResult result)
    {
        foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
    }
}

/// <summary>Shared admin view paths.</summary>
public static class AdminViews
{
    /// <summary>The add / edit page whose fields come from the form view model.</summary>
    public const string CrudForm = "~/Areas/Admin/Views/Shared/CrudForm.cshtml";
}
