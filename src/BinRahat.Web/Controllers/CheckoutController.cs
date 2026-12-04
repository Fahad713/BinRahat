using AutoMapper;
using BinRahat.Web.Mapping;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Checkout;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>
/// Checkout (contact and address, delivery, payment), the cash on delivery text-message code page,
/// and the hand-off to JazzCash / Easypaisa. Provider returns live in PaymentsController.
/// </summary>
[Route("checkout")]
public class CheckoutController(IOrderService orderService, IAddressService addresses, IMapper mapper) : Controller
{
    // ---------- Checkout ----------

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var summary = await orderService.GetCheckoutSummaryAsync(ct);
        if (summary.Cart.IsEmpty) return Redirect(CheckoutViewProfile.CartUrl);

        var page = mapper.Map<CheckoutPageViewModel>(summary);
        if (await addresses.GetDefaultAsync(ct) is { } saved) mapper.Map(saved, page.Form);
        return View(page);
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind(Prefix = nameof(CheckoutPageViewModel.Form))] CheckoutFormViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var placed = await orderService.PlaceOrderAsync(mapper.Map<PlaceOrderDto>(form), ct);
            if (placed.Succeeded) return Redirect(CheckoutViewProfile.NextStepUrl(placed.Data!));
            foreach (var error in placed.Errors) ModelState.AddModelError(string.Empty, error);
        }

        var summary = await orderService.GetCheckoutSummaryAsync(ct);
        if (summary.Cart.IsEmpty) return Redirect(CheckoutViewProfile.CartUrl);

        var page = mapper.Map<CheckoutPageViewModel>(summary);
        page.Form = form;
        return View(page);
    }

    // ---------- Cash on delivery code ----------

    [HttpGet("verify/{orderNumber}")]
    public async Task<IActionResult> Verify(string orderNumber, CancellationToken ct)
    {
        var order = await orderService.GetForCustomerAsync(orderNumber, ct);
        if (order is null) return NotFound();
        if (!order.AwaitingVerification) return Redirect(CheckoutViewProfile.ConfirmationUrl(order.OrderNumber));

        var sent = await orderService.SendCodOtpAsync(order.OrderNumber, ct);
        var page = mapper.Map<CodVerifyViewModel>(order);
        mapper.Map(sent, page);
        return View(page);
    }

    [HttpPost("verify/{orderNumber}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify(string orderNumber, CodVerifyViewModel form, CancellationToken ct)
    {
        var order = await orderService.GetForCustomerAsync(orderNumber, ct);
        if (order is null) return NotFound();
        if (!order.AwaitingVerification) return Redirect(CheckoutViewProfile.ConfirmationUrl(order.OrderNumber));

        if (ModelState.IsValid)
        {
            var result = await orderService.VerifyCodOtpAsync(order.OrderNumber, form.Code!, ct);
            if (result.Succeeded) return Redirect(CheckoutViewProfile.ConfirmationUrl(order.OrderNumber));
            foreach (var error in result.Errors) ModelState.AddModelError(nameof(CodVerifyViewModel.Code), error);
        }

        // Re-show the page without sending another code; the phone and development code come back from hidden fields.
        mapper.Map(order, form);
        return View(form);
    }

    [HttpPost("verify/{orderNumber}/resend")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resend(string orderNumber, CancellationToken ct)
    {
        var order = await orderService.GetForCustomerAsync(orderNumber, ct);
        if (order is null) return NotFound();
        if (!order.AwaitingVerification) return Redirect(CheckoutViewProfile.ConfirmationUrl(order.OrderNumber));

        var sent = await orderService.SendCodOtpAsync(order.OrderNumber, ct);
        var page = mapper.Map<CodVerifyViewModel>(order);
        mapper.Map(sent, page, o => o.Items[CheckoutViewProfile.ResendItem] = true);
        return View(nameof(Verify), page);
    }

    // ---------- Online payment ----------

    [HttpGet("pay/{orderNumber}")]
    public async Task<IActionResult> Pay(string orderNumber, CancellationToken ct)
    {
        var order = await orderService.GetForCustomerAsync(orderNumber, ct);
        if (order is null) return NotFound();
        if (order.AwaitingVerification) return Redirect(CheckoutViewProfile.VerifyUrl(order.OrderNumber));
        if (!order.AwaitingPayment) return Redirect(CheckoutViewProfile.ConfirmationUrl(order.OrderNumber));

        var start = await orderService.StartPaymentAsync(order.OrderNumber, ct);
        if (start.Succeeded)
            return View("_AutoPostForm", mapper.Map<AutoPostFormViewModel>(start.Data, o => o.Items[CheckoutViewProfile.AutoPostKindItem] = AutoPostKind.ToProvider));

        var problem = mapper.Map<ServiceResult, PaymentProblemViewModel>(start);
        mapper.Map(order, problem);
        return View("PaymentProblem", problem);
    }

    /// <summary>Switch an unpaid order to another method (posted by the payment problem and confirmation pages).</summary>
    [HttpPost("pay/{orderNumber}/method")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeMethod(string orderNumber, PaymentMethod method, CancellationToken ct)
    {
        var changed = await orderService.ChangePaymentMethodAsync(orderNumber, method, ct);
        if (changed.Succeeded) return Redirect(CheckoutViewProfile.NextStepUrl(changed.Data!));

        TempData["PaymentMessage"] = changed.Errors.FirstOrDefault();
        return Redirect(CheckoutViewProfile.ConfirmationUrl(orderNumber));
    }
}
