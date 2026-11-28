using AutoMapper;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.ViewModels.Admin.Orders;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Admin orders: the list, one order, and moving it along (Confirmed, Shipped and Delivered notify the customer).</summary>
[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
[Route("admin/orders")]
public class OrdersController(IOrderService orderService, IMapper mapper) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] AdminOrderQueryModel query, CancellationToken ct)
    {
        var page = await orderService.GetPageAsync(query.Page, query.Status, query.Q, ct);
        var model = mapper.Map<AdminOrderListViewModel>(page);
        mapper.Map(query, model);
        return View(model);
    }

    [HttpGet("details/{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var order = await orderService.GetByIdAsync(id, ct);
        return order is null ? NotFound() : View(mapper.Map<AdminOrderDetailsViewModel>(order));
    }

    [HttpPost("details/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Details(int id, [Bind(Prefix = "Form")] UpdateOrderStatusViewModel form, CancellationToken ct)
    {
        form.OrderId = id;
        if (ModelState.IsValid)
        {
            var result = await orderService.UpdateStatusAsync(mapper.Map<UpdateOrderStatusDto>(form), ct);
            if (result.Succeeded)
            {
                TempData["Toast"] = $"Order {result.Data?.OrderNumber} is now {OrderDisplay.Status(form.Status).ToLowerInvariant()}.";
                return RedirectToAction(nameof(Details), new { id });
            }
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
        }

        var order = await orderService.GetByIdAsync(id, ct);
        if (order is null) return NotFound();

        var model = mapper.Map<AdminOrderDetailsViewModel>(order);
        model.Form = form;
        return View(model);
    }
}
