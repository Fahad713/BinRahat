using AutoMapper;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.ViewModels.Admin.Orders;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>
/// Admin orders: the list (status, payment, date and search filters), one order, moving it along
/// (Confirmed, Shipped and Delivered notify the customer), marking cash on delivery paid, and the invoice.
/// </summary>
[Route("admin/orders")]
public class OrdersController(IOrderService orderService, IStoreSettingService storeSettings, TimeProvider clock, IMapper mapper) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] AdminOrderQueryModel query, CancellationToken ct)
    {
        var page = await orderService.GetPageAsync(mapper.Map<OrderAdminQueryDto>(query), ct);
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
    public async Task<IActionResult> Details(int id, [Bind(Prefix = "Form")] UpdateOrderStatusViewModel form, CancellationToken ct)
    {
        form.OrderId = id;
        if (ModelState.IsValid)
        {
            var result = await orderService.UpdateStatusAsync(mapper.Map<UpdateOrderStatusDto>(form), ct);
            if (result.Succeeded)
            {
                Toast($"Order {result.Data?.OrderNumber} is now {OrderDisplay.Status(form.Status).ToLowerInvariant()}.");
                return RedirectToAction(nameof(Details), new { id });
            }
            AddErrors(result);
        }

        var order = await orderService.GetByIdAsync(id, ct);
        if (order is null) return NotFound();

        var model = mapper.Map<AdminOrderDetailsViewModel>(order);
        model.Form = form;
        return View(model);
    }

    [HttpPost("details/{id:int}/mark-paid")]
    public async Task<IActionResult> MarkPaid(int id, CancellationToken ct)
    {
        var result = await orderService.MarkPaidAsync(id, ct);
        Toast(result.Succeeded ? "Marked as paid." : string.Join(" ", result.Errors));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet("details/{id:int}/invoice")]
    public async Task<IActionResult> Invoice(int id, CancellationToken ct)
    {
        var order = await orderService.GetByIdAsync(id, ct);
        if (order is null) return NotFound();

        return View(new AdminInvoiceViewModel
        {
            Order = mapper.Map<AdminOrderDetailsViewModel>(order),
            Store = mapper.Map<InvoiceStoreViewModel>(await storeSettings.GetStoreInfoAsync(ct)),
            PrintedAtText = DateDisplay.DateTimeText(clock.GetUtcNow().UtcDateTime)
        });
    }
}
