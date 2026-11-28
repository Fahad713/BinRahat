using AutoMapper;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>The whole collection (/shop) and one category (/shop/{slug}), with filters, sort and pages.</summary>
public class ShopController(IProductService productService, ICategoryService categoryService, IMapper mapper) : Controller
{
    [HttpGet("shop")]
    public Task<IActionResult> Index([FromQuery] ShopQueryModel query, CancellationToken ct) =>
        ListingAsync(null, query, ct);

    [HttpGet("shop/{categorySlug}")]
    public Task<IActionResult> Category(string categorySlug, [FromQuery] ShopQueryModel query, CancellationToken ct) =>
        ListingAsync(categorySlug, query, ct);

    private async Task<IActionResult> ListingAsync(string? categorySlug, ShopQueryModel query, CancellationToken ct)
    {
        var filter = mapper.Map<ProductFilterDto>(query);
        filter.ScopeCategorySlug = categorySlug;

        var listing = await productService.GetListingAsync(filter, ct);
        if (categorySlug is not null && listing.ScopeCategory is null) return NotFound();
        if (listing.Products.Page > 1 && listing.Products.Items.Count == 0) return NotFound();

        var model = mapper.Map<ShopPageViewModel>(listing);
        if (model.IsAllProducts)
        {
            var categories = await categoryService.GetAllAsync(ct: ct);
            model.CategoryTiles = mapper.Map<List<CategoryTileViewModel>>(
                categories.Where(c => c.ParentCategoryId is null && c.ShowInMenu).Take(4));
        }

        return View("Index", model);
    }
}
