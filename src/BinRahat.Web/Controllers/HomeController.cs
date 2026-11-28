using System.Diagnostics;
using BinRahat.Web.Models.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

public class HomeController : Controller
{
    /// <summary>Phase 2 preview page. The real homepage (hero slider, featured products...) arrives in phase 3.</summary>
    public IActionResult Index() => View();

    /// <summary>Living style guide: colours, type, buttons, forms, cards. Handy while building later phases.</summary>
    [Route("style-guide")]
    public IActionResult StyleGuide() => View();

    [Route("error/{statusCode:int}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int statusCode)
    {
        var model = new ErrorViewModel
        {
            StatusCode = statusCode,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        };
        Response.StatusCode = statusCode;
        return statusCode == StatusCodes.Status404NotFound ? View("NotFound", model) : View("Error", model);
    }
}
