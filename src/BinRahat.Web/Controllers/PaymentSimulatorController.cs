using AutoMapper;
using BinRahat.Web.Mapping;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Checkout;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>
/// Development only ("Payments:UseSimulator"): a stand-in for the JazzCash and Easypaisa payment pages, so the
/// whole payment flow can be tried without merchant accounts. Every action is a 404 when the simulator is off.
/// It imitates an outside site, so it takes plain posts like the real providers do (no anti-forgery token).
/// </summary>
[Route("payments/simulator")]
[IgnoreAntiforgeryToken]
public class PaymentSimulatorController(IPaymentSimulatorService simulator, IMapper mapper) : Controller
{
    private const string ApproveField = "approve";

    /// <summary>The store auto-posts the JazzCash request here.</summary>
    [HttpPost("jazzcash")]
    public IActionResult JazzCash() => ShowPage(PaymentMethod.JazzCash);

    /// <summary>The store auto-posts the Easypaisa request here.</summary>
    [HttpPost("easypaisa")]
    public IActionResult Easypaisa() => ShowPage(PaymentMethod.Easypaisa);

    [HttpPost("jazzcash/answer")]
    public IActionResult JazzCashAnswer(bool approve)
    {
        if (!simulator.IsEnabled) return NotFound();

        var result = simulator.BuildJazzCashResult(PostedFields(), approve);
        return result is null
            ? Failed()
            : View("_AutoPostForm", mapper.Map<AutoPostFormViewModel>(result,
                o => o.Items[CheckoutViewProfile.AutoPostKindItem] = AutoPostKind.BackToStore));
    }

    [HttpPost("easypaisa/answer")]
    public IActionResult EasypaisaAnswer(bool approve)
    {
        if (!simulator.IsEnabled) return NotFound();

        var url = simulator.BuildEasypaisaTokenRedirect(PostedFields(), approve);
        return url is null ? Failed() : Redirect(url);
    }

    /// <summary>Easypaisa's confirm step: the store auto-posts the auth token here.</summary>
    [HttpPost("easypaisa/confirm")]
    public IActionResult EasypaisaConfirm([FromForm(Name = "auth_token")] string? authToken, [FromForm(Name = "postBackURL")] string? postBackUrl)
    {
        if (!simulator.IsEnabled) return NotFound();
        if (string.IsNullOrEmpty(authToken) || string.IsNullOrEmpty(postBackUrl)) return Failed();

        var url = simulator.BuildEasypaisaCompleteRedirect(authToken, postBackUrl);
        return url is null ? Failed() : Redirect(url);
    }

    private IActionResult ShowPage(PaymentMethod method)
    {
        if (!simulator.IsEnabled) return NotFound();
        return View("Index", mapper.Map<PaymentSimulatorPageViewModel>(simulator.Describe(method, PostedFields())));
    }

    private ViewResult Failed() => View("Problem");

    /// <summary>The fields exactly as posted, minus the simulator's own Pay / Decline choice.</summary>
    private Dictionary<string, string> PostedFields() =>
        Request.HasFormContentType
            ? Request.Form.Where(f => f.Key != ApproveField).ToDictionary(f => f.Key, f => f.Value.ToString())
            : [];
}
