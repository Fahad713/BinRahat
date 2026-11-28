using AutoMapper;
using BinRahat.Web.Models.DTOs.NewsletterSubscriber;
using BinRahat.Web.Models.ViewModels.Newsletter;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

[Route("newsletter")]
public class NewsletterController(INewsletterService newsletterService, IMapper mapper) : Controller
{
    /// <summary>Footer signup. Answers JSON for the inline form, or redirects back without JavaScript.</summary>
    [HttpPost("subscribe")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(NewsletterSignupViewModel model, CancellationToken ct)
    {
        var isAjax = Request.Headers.XRequestedWith == "XMLHttpRequest";

        string message;
        bool ok;
        if (!ModelState.IsValid)
        {
            ok = false;
            message = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Enter a valid email address.";
        }
        else
        {
            var result = await newsletterService.SubscribeAsync(mapper.Map<SubscribeNewsletterDto>(model), ct);
            ok = result.Succeeded;
            message = ok ? "Thank you. You're on the list." : result.Errors.FirstOrDefault() ?? "Please try again.";
        }

        if (isAjax) return ok ? Ok(new { message }) : BadRequest(new { message });

        TempData["Toast"] = message;
        var referer = Request.Headers.Referer.ToString();
        return Url.IsLocalUrl(referer) ? LocalRedirect(referer) : RedirectToAction("Index", "Home");
    }
}
