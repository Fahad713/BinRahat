using AutoMapper;
using BinRahat.Web.Mapping;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Checkout;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>
/// Where JazzCash and Easypaisa send the customer back. The providers post (or redirect) here from their own site,
/// so there is no anti-forgery token; the payment service checks the provider's signature instead.
/// Paths match <see cref="Models.Options.PaymentSettings"/> (JazzCash ReturnPath, Easypaisa ReturnPath and CompletePath).
/// </summary>
[Route("payments")]
[IgnoreAntiforgeryToken]
public class PaymentsController(IOrderService orderService, IMapper mapper) : Controller
{
    [HttpPost("jazzcash/return")]
    public Task<IActionResult> JazzCashReturn(CancellationToken ct) => HandleReturnAsync(PaymentMethod.JazzCash, ct);

    /// <summary>Easypaisa step 1 result: comes back with an auth token, then auto-posts to the confirm step.</summary>
    [HttpGet("easypaisa/return")]
    [HttpPost("easypaisa/return")]
    public Task<IActionResult> EasypaisaReturn(CancellationToken ct) => HandleReturnAsync(PaymentMethod.Easypaisa, ct);

    /// <summary>Easypaisa final result after the confirm step.</summary>
    [HttpGet("easypaisa/complete")]
    [HttpPost("easypaisa/complete")]
    public Task<IActionResult> EasypaisaComplete(CancellationToken ct) => HandleReturnAsync(PaymentMethod.Easypaisa, ct);

    private async Task<IActionResult> HandleReturnAsync(PaymentMethod method, CancellationToken ct)
    {
        var result = await orderService.HandlePaymentReturnAsync(method, RequestFields(), ct);

        if (result.Continuation is not null)
            return View("_AutoPostForm", mapper.Map<AutoPostFormViewModel>(result.Continuation,
                o => o.Items[CheckoutViewProfile.AutoPostKindItem] = AutoPostKind.ProviderConfirm));

        if (string.IsNullOrEmpty(result.OrderNumber))
            return View("Problem", mapper.Map<PaymentProblemViewModel>(result));

        TempData["PaymentMessage"] = result.Message;
        return Redirect(CheckoutViewProfile.ConfirmationUrl(result.OrderNumber));
    }

    /// <summary>The provider's fields from the posted form, or from the query string on a redirect.</summary>
    private Dictionary<string, string> RequestFields() =>
        Request.HasFormContentType
            ? Request.Form.ToDictionary(f => f.Key, f => f.Value.ToString())
            : Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString());
}
