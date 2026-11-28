using AutoMapper;
using BinRahat.Web.Mapping;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Models.ViewModels.Product;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>The product page and its review form. The quick view (/products/{slug}/quick-view) lives in QuickViewController.</summary>
[Route("products/{slug}")]
public class ProductController(
    IProductService productService,
    IReviewService reviewService,
    IStoreSettingService storeSettings,
    ICurrentUserService currentUser,
    IMapper mapper) : Controller
{
    public const string ReviewThanks = "Thank you. Your review will appear once it's approved.";

    [HttpGet("")]
    public async Task<IActionResult> Index(string slug, CancellationToken ct)
    {
        var product = await productService.GetDetailAsync(slug, ct);
        if (product is null) return NotFound();

        var page = await BuildPageAsync(product, ct);
        page.ReviewForm.Name = currentUser.IsAuthenticated ? currentUser.FullName ?? string.Empty : string.Empty;
        return View(page);
    }

    [HttpPost("reviews")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(string slug, [Bind(Prefix = nameof(ProductPageViewModel.ReviewForm))] ProductReviewFormViewModel form, CancellationToken ct)
    {
        var product = await productService.GetDetailAsync(slug, ct);
        if (product is null) return NotFound();

        if (ModelState.IsValid)
        {
            form.ProductId = product.Id;
            var result = await reviewService.CreateAsync(mapper.Map<CreateReviewDto>(form), ct);
            if (result.Succeeded)
            {
                TempData["Toast"] = ReviewThanks;
                return Redirect(CatalogViewProfile.ProductUrl(product.Slug) + "#reviews");
            }
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
        }

        var page = await BuildPageAsync(product, ct);
        page.ReviewForm = form;
        page.ReviewFormOpen = true;
        return View(nameof(Index), page);
    }

    /// <summary>Composes the page from the already-mapped pieces: detail, reviews, related cards and delivery lines.</summary>
    private async Task<ProductPageViewModel> BuildPageAsync(ProductDetailDto product, CancellationToken ct)
    {
        var page = mapper.Map<ProductPageViewModel>(product);
        page.Reviews = mapper.Map<ProductReviewsViewModel>(await reviewService.GetSummaryAsync(product.Id, 10, ct));
        page.Related = mapper.Map<List<ProductCardViewModel>>(await productService.GetRelatedAsync(product, 4, ct));
        page.Shipping = mapper.Map<ProductShippingViewModel>(await storeSettings.GetStoreInfoAsync(ct));
        return page;
    }
}
