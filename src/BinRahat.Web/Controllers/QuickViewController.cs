using AutoMapper;
using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>The quick-view pop-up opened from any product card.</summary>
public class QuickViewController(IProductService productService, IMapper mapper) : Controller
{
    [HttpGet("products/{slug}/quick-view")]
    public async Task<IActionResult> Index(string slug, CancellationToken ct)
    {
        var product = await productService.GetDetailAsync(slug, ct);
        if (product is null) return NotFound();
        return PartialView("Catalog/_QuickView", mapper.Map<ProductPurchaseViewModel>(product));
    }
}
