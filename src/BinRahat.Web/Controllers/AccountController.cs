using AutoMapper;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.ViewModels.Account;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

[Route("account")]
public class AccountController(IAccountService accountService, IMapper mapper) : Controller
{
    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null) =>
        User.Identity?.IsAuthenticated == true ? RedirectToLocal(returnUrl) : View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await accountService.LoginAsync(mapper.Map<LoginDto>(model), ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Sign in failed.");
            return View(model);
        }

        if (result.IsAdmin && string.IsNullOrEmpty(model.ReturnUrl))
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpGet("register")]
    public IActionResult Register(string? returnUrl = null) => View(new RegisterViewModel { ReturnUrl = returnUrl });

    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await accountService.RegisterCustomerAsync(mapper.Map<RegisterDto>(model), ct);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
            return View(model);
        }

        TempData["Toast"] = "Welcome to Bin Rahat. Your account is ready.";
        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpPost("logout")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await accountService.LogoutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet("access-denied")]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToLocal(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
}
