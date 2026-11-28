using AutoMapper;
using BinRahat.Web.Models.ViewModels.Orders;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>Order confirmation (with the one-click account offer) and Track your order.</summary>
public class OrderController(IOrderService orderService, ICurrentUserService currentUser, IMapper mapper) : Controller
{
    public const string NotFoundMessage = "We couldn't find an order with that number and phone. Please check both and try again.";

    [HttpGet("order/confirmation/{orderNumber}")]
    public async Task<IActionResult> Confirmation(string orderNumber, CancellationToken ct)
    {
        var model = await BuildConfirmationAsync(orderNumber, ct);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost("order/confirmation/{orderNumber}/account")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAccount(string orderNumber, CreateAccountFromOrderViewModel account, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await orderService.CreateAccountFromOrderAsync(orderNumber, account.Password, ct);
            if (result.Succeeded)
            {
                TempData["Toast"] = "Your account is ready and you're signed in. Your order is saved to it.";
                return RedirectToAction(nameof(Confirmation), new { orderNumber });
            }
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
        }

        var model = await BuildConfirmationAsync(orderNumber, ct);
        return model is null ? NotFound() : View(nameof(Confirmation), model);
    }

    [HttpGet("track-order")]
    public IActionResult Track(string? number) =>
        View(new TrackOrderViewModel { OrderNumber = number?.Trim() ?? string.Empty });

    [HttpPost("track-order")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Track(TrackOrderViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var order = await orderService.TrackAsync(model.OrderNumber, model.Phone, ct);
        if (order is null) model.NotFound = true;
        else model.Result = mapper.Map<TrackedOrderViewModel>(order);
        return View(model);
    }

    private async Task<OrderConfirmationViewModel?> BuildConfirmationAsync(string orderNumber, CancellationToken ct)
    {
        var order = await orderService.GetForCustomerAsync(orderNumber, ct);
        if (order is null) return null;

        var model = mapper.Map<OrderConfirmationViewModel>(order);
        model.PaymentMessage = TempData["PaymentMessage"] as string;
        model.ShowAccountOffer = !currentUser.IsAuthenticated && !string.IsNullOrWhiteSpace(model.Email);
        return model;
    }
}
