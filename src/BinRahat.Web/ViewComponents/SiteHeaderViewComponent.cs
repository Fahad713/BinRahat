using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.ViewComponents;

/// <summary>Announcement bar, header, Shop menu, search overlay and mobile menu.</summary>
public class SiteHeaderViewComponent(ILayoutService layoutService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() => View(await layoutService.GetHeaderAsync(HttpContext.RequestAborted));
}
