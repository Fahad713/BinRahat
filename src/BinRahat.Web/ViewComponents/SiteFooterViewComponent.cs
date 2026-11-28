using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.ViewComponents;

public class SiteFooterViewComponent(ILayoutService layoutService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() => View(await layoutService.GetFooterAsync(HttpContext.RequestAborted));
}
