using AutoMapper;
using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.ViewModels.Cart;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace BinRahat.Web.Controllers;

/// <summary>
/// The cart page, the cart drawer and every cart change. With JavaScript (header X-Requested-With: XMLHttpRequest)
/// each POST answers JSON { ok, message, count, drawerHtml, pageHtml } so the page swaps the fresh HTML in;
/// without it the POST sets a toast and redirects (post/redirect/get).
/// </summary>
[Route("cart")]
public class CartController(ICartService cartService, ICompositeViewEngine viewEngine, IMapper mapper) : Controller
{
    public const string DrawerView = "_Drawer";
    public const string PageContentView = "_CartContent";
    /// <summary>Sent by the cart page so the answer also carries the refreshed page fragment.</summary>
    public const string PageHeader = "X-Cart-View";
    public const string DiscountErrorKey = "DiscountError";

    [HttpGet("")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var cart = mapper.Map<CartViewModel>(await cartService.GetCartAsync(ct));
        return View(cart);
    }

    /// <summary>The drawer body, fetched the first time the drawer opens.</summary>
    [HttpGet("drawer")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Drawer(CancellationToken ct)
    {
        var cart = mapper.Map<CartViewModel>(await cartService.GetCartAsync(ct));
        return PartialView(DrawerView, cart);
    }

    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add([FromForm] int variantId, [FromForm] int quantity = 1, [FromForm] string? returnUrl = null, CancellationToken ct = default)
    {
        var result = await cartService.AddAsync(variantId, quantity, ct);
        return await RespondAsync(result, "Added to your cart.", result.Succeeded ? null : BackUrl(returnUrl), ct);
    }

    [HttpPost("update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromForm] int itemId, [FromForm] int quantity, CancellationToken ct)
    {
        var result = await cartService.UpdateQuantityAsync(itemId, quantity, ct);
        return await RespondAsync(result, quantity <= 0 ? "Removed from your cart." : "Your cart is updated.", null, ct);
    }

    [HttpPost("remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove([FromForm] int itemId, CancellationToken ct)
    {
        var result = await cartService.RemoveAsync(itemId, ct);
        return await RespondAsync(result, "Removed from your cart.", null, ct);
    }

    [HttpPost("discount")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Discount([FromForm] string? code, CancellationToken ct)
    {
        var result = await cartService.ApplyDiscountAsync(code ?? string.Empty, ct);
        if (!result.Succeeded && !IsAjax)
        {
            TempData[DiscountErrorKey] = FirstError(result);
            return LocalRedirect("/cart#discount");
        }
        return await RespondAsync(result, result.Data?.DiscountMessage ?? "Your discount code is applied.", null, ct);
    }

    [HttpPost("discount/remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveDiscount(CancellationToken ct)
    {
        var result = await cartService.RemoveDiscountAsync(ct);
        return await RespondAsync(result, "Discount code removed.", null, ct);
    }

    private bool IsAjax => Request.Headers.XRequestedWith == "XMLHttpRequest";

    private static string FirstError(ServiceResult result) => result.Errors.FirstOrDefault() ?? "Please try again.";

    /// <summary>A local return address for a failed add (the product page), falling back to the cart.</summary>
    private string BackUrl(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl)) return returnUrl!;
        var referer = Request.GetTypedHeaders().Referer;
        return referer is not null && referer.Host == Request.Host.Host && Url.IsLocalUrl(referer.PathAndQuery) ? referer.PathAndQuery : "/cart";
    }

    /// <summary>JSON with the fresh drawer (and page) HTML for fetch, or a toast and redirect for plain forms.</summary>
    private async Task<IActionResult> RespondAsync(ServiceResult<CartDto> result, string successMessage, string? redirectTo, CancellationToken ct)
    {
        var message = result.Succeeded ? successMessage : FirstError(result);

        if (!IsAjax)
        {
            TempData["Toast"] = message;
            return LocalRedirect(redirectTo ?? "/cart");
        }

        var cart = mapper.Map<CartViewModel>(result.Data ?? await cartService.GetCartAsync(ct));
        var body = new
        {
            ok = result.Succeeded,
            message,
            count = cart.ItemCount,
            drawerHtml = await RenderPartialAsync(DrawerView, cart),
            pageHtml = Request.Headers.ContainsKey(PageHeader) ? await RenderPartialAsync(PageContentView, cart) : null
        };
        return result.Succeeded ? Ok(body) : BadRequest(body);
    }

    /// <summary>Renders a partial from Views/Cart to a string so it can travel inside the JSON answer.</summary>
    private async Task<string> RenderPartialAsync(string viewName, CartViewModel model)
    {
        var found = viewEngine.FindView(ControllerContext, viewName, isMainPage: false);
        if (!found.Success) throw new InvalidOperationException($"Cart view '{viewName}' was not found.");

        await using var writer = new StringWriter();
        var viewData = new ViewDataDictionary<CartViewModel>(ViewData, model);
        var context = new ViewContext(ControllerContext, found.View, viewData, TempData, writer, new HtmlHelperOptions());
        await found.View.RenderAsync(context);
        return writer.ToString();
    }
}
