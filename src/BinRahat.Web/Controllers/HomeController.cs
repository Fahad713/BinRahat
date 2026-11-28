using System.Diagnostics;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Models.ViewModels.Home;
using BinRahat.Web.Models.ViewModels.Shared;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

public class HomeController(
    IHomeContentService homeContent,
    IProductService products,
    ICategoryService categories,
    IMapper mapper) : Controller
{
    public const int ProductsPerTab = 8;

    /// <summary>The homepage: hero slider, featured products, categories, testimonials, brands, newsletter.</summary>
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        // Calls run one after another: they share one DbContext.
        var model = new HomeIndexViewModel
        {
            Slides = mapper.Map<List<HeroSlideViewModel>>(await homeContent.GetHeroSlidesAsync(ct)),
            Tabs =
            [
                await TabAsync("new", "New arrivals", new ProductFilterDto { NewArrivalsOnly = true, Sort = ProductSort.Newest }, ct),
                await TabAsync("best", "Best sellers", new ProductFilterDto { FeaturedOnly = true }, ct),
                await TabAsync("sale", "On sale", new ProductFilterDto { OnSaleOnly = true }, ct)
            ],
            Categories = mapper.Map<List<HomeCategoryTileViewModel>>(
                (await categories.GetAllAsync(ct: ct)).Where(c => c.ParentCategoryId is null && c.ShowInMenu)),
            Testimonials = mapper.Map<List<TestimonialViewModel>>(await homeContent.GetTestimonialsAsync(ct)),
            Brands = mapper.Map<List<HomeBrandViewModel>>(await homeContent.GetHomeBrandsAsync(ct))
        };
        model.Tabs.RemoveAll(t => t.Products.Count == 0);
        return View(model);
    }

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

    private async Task<HomeProductTabViewModel> TabAsync(string key, string label, ProductFilterDto filter, CancellationToken ct)
    {
        filter.PageSize = ProductsPerTab;
        var cards = await products.GetCardsAsync(filter, ct);
        return new HomeProductTabViewModel
        {
            Key = key,
            Label = label,
            Products = mapper.Map<List<ProductCardViewModel>>(cards.Items)
        };
    }
}
