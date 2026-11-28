using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

[Route("wishlist")]
public class WishlistController(IWishlistService wishlistService) : Controller
{
    /// <summary>Heart button on cards and product pages. Guests get 401 with a sign-in link.</summary>
    [HttpPost("toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle([FromForm] int productId, [FromForm] string? returnUrl, CancellationToken ct)
    {
        var isAjax = Request.Headers.XRequestedWith == "XMLHttpRequest";
        var back = Url.IsLocalUrl(returnUrl) ? returnUrl! : "/";

        if (User.Identity?.IsAuthenticated != true)
        {
            var login = "/account/login?returnUrl=" + Uri.EscapeDataString(back);
            return isAjax ? Unauthorized(new { message = "Sign in to save items to your wishlist.", login }) : LocalRedirect(login);
        }

        var result = await wishlistService.ToggleAsync(productId, ct);
        var message = result.Succeeded
            ? (result.Data ? "Saved to your wishlist." : "Removed from your wishlist.")
            : result.Errors.FirstOrDefault() ?? "Please try again.";

        if (isAjax) return result.Succeeded ? Ok(new { saved = result.Data, message }) : BadRequest(new { message });

        TempData["Toast"] = message;
        return LocalRedirect(back);
    }
}
