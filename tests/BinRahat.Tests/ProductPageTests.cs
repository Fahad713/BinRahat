using System.Text.Json;
using BinRahat.Web.Controllers;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.ViewModels.Product;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace BinRahat.Tests;

/// <summary>Product page: the page mapping, structured data and the thin controller (view, 404, review PRG).</summary>
public class ProductPageTests
{
    private static ProductDetailDto Detail(string slug = "heritage-chronograph") => new()
    {
        Id = 7,
        Name = "Heritage Chronograph",
        Slug = slug,
        Sku = "BR-HC",
        ShortDescription = "A 40 mm chronograph.",
        Description = "<p>Sunburst dial.</p>",
        Price = 42900,
        CompareAtPrice = 48500,
        CategoryName = "Chronograph",
        CategorySlug = "watches-chronograph",
        ParentCategoryName = "Watches",
        ParentCategorySlug = "watches",
        BrandName = "Indus Time",
        Images = [new() { Id = 1, Url = "/images/sample/a.svg" }, new() { Id = 2, Url = "/images/sample/b.svg", AltText = "Back" }],
        Options =
        [
            new() { Id = 1, Name = "Colour", Values = [new() { Id = 10, Value = "Brown" }, new() { Id = 11, Value = "Black" }] },
            new() { Id = 2, Name = "Size", Values = [new() { Id = 20, Value = "M" }, new() { Id = 21, Value = "XL" }] }
        ],
        Variants =
        [
            new() { Id = 100, Sku = "BR-HC-BRN-XL", Title = "Brown / XL", Price = 42900, StockQuantity = 0, IsDefault = true, OptionValueIds = [10, 21] },
            new() { Id = 101, Sku = "BR-HC-BRN-M", Title = "Brown / M", Price = 42900, StockQuantity = 3, OptionValueIds = [10, 20] }
        ]
    };

    private static ReviewSummaryDto Summary(int total = 4) => new()
    {
        ProductId = 7,
        AverageRating = total == 0 ? 0 : 4.5m,
        TotalCount = total,
        StarCounts = total == 0 ? new int[5] : [0, 0, 0, 2, 2],
        Reviews = total == 0 ? [] : [new() { Id = 1, ReviewerName = "Ayesha", Rating = 5, Title = "Lovely", Body = "Beautiful dial.", IsVerifiedPurchase = true, CreatedAt = new DateTime(2026, 11, 12) }]
    };

    [Fact]
    public void Detail_maps_to_page_with_breadcrumbs_specs_and_starting_sku()
    {
        var page = TestHelpers.CreateMapper().Map<ProductPageViewModel>(Detail());

        Assert.Equal("Indus Time · Chronograph", page.Eyebrow);
        Assert.Equal("/products/heritage-chronograph", page.Url);
        Assert.Equal("Heritage Chronograph", page.PageTitle);
        Assert.Equal("A 40 mm chronograph.", page.MetaDescription);
        Assert.Equal("BR-HC-BRN-M", page.Sku); // the default variant is sold out, so the first in-stock one
        Assert.False(page.ShowSizeGuide); // watch strap sizes are not clothing
        Assert.Equal(["Home", "Shop", "Watches", "Chronograph", "Heritage Chronograph"], page.Breadcrumbs.Select(c => c.Name));
        Assert.Equal("/shop/watches-chronograph", page.Breadcrumbs[3].Url);
        Assert.Null(page.Breadcrumbs[^1].Url);
        Assert.Contains(page.Specifications, s => s.Label == "Colours" && s.Value == "Brown, Black");
        Assert.Contains(page.Specifications, s => s.Label == "Brand" && s.Value == "Indus Time");
        Assert.Equal(2, page.Offers.Count);
        Assert.Equal("Rs 42,900", page.Purchase.PriceText);
        Assert.Equal("Back", page.Purchase.Images[1].Alt);
    }

    [Fact]
    public void Meta_fields_win_and_clothing_with_sizes_gets_the_size_guide()
    {
        var detail = Detail("oxford");
        detail.MetaTitle = "Oxford shirt | cotton";
        detail.MetaDescription = "Crisp cotton.";
        detail.ParentCategorySlug = "men";
        var page = TestHelpers.CreateMapper().Map<ProductPageViewModel>(detail);

        Assert.Equal("Oxford shirt | cotton", page.PageTitle);
        Assert.Equal("Crisp cotton.", page.MetaDescription);
        Assert.True(page.ShowSizeGuide);
    }

    [Fact]
    public void Review_summary_maps_bars_from_five_to_one_and_dates()
    {
        var reviews = TestHelpers.CreateMapper().Map<ProductReviewsViewModel>(Summary());

        Assert.Equal("4.5", reviews.AverageText);
        Assert.Equal([5, 4, 3, 2, 1], reviews.Bars.Select(b => b.Stars));
        Assert.Equal([50, 50, 0, 0, 0], reviews.Bars.Select(b => b.Percent));
        Assert.Equal("12 Nov 2026", reviews.Items[0].DateText);
        Assert.Equal("2026-11-12", reviews.Items[0].DateIso);
    }

    [Fact]
    public void Shipping_lines_hide_when_not_set()
    {
        var mapper = TestHelpers.CreateMapper();
        var none = mapper.Map<ProductShippingViewModel>(new StoreInfoDto());
        var set = mapper.Map<ProductShippingViewModel>(new StoreInfoDto { ShippingFlatFee = 250, ShippingFreeAbove = 5000 });

        Assert.Null(none.FlatFeeText);
        Assert.Null(none.FreeAboveText);
        Assert.Equal("Rs 250", set.FlatFeeText);
        Assert.Equal("Rs 5,000", set.FreeAboveText);
    }

    [Fact]
    public void Structured_data_has_pkr_offers_and_rating_only_with_reviews()
    {
        var mapper = TestHelpers.CreateMapper();
        var page = mapper.Map<ProductPageViewModel>(Detail());
        page.Reviews = mapper.Map<ProductReviewsViewModel>(Summary());

        using var json = JsonDocument.Parse(ProductStructuredData.Product(page, "https://binrahat.pk"));
        var root = json.RootElement;
        Assert.Equal("Product", root.GetProperty("@type").GetString());
        Assert.Equal("https://binrahat.pk/images/sample/a.svg", root.GetProperty("image")[0].GetString());
        var offers = root.GetProperty("offers");
        Assert.Equal(2, offers.GetArrayLength());
        Assert.Equal("PKR", offers[0].GetProperty("priceCurrency").GetString());
        Assert.Equal("https://schema.org/OutOfStock", offers[0].GetProperty("availability").GetString());
        Assert.Equal(4, root.GetProperty("aggregateRating").GetProperty("reviewCount").GetInt32());
        Assert.Equal(1, root.GetProperty("review").GetArrayLength());

        page.Reviews = mapper.Map<ProductReviewsViewModel>(Summary(0));
        using var noReviews = JsonDocument.Parse(ProductStructuredData.Product(page, "https://binrahat.pk"));
        Assert.False(noReviews.RootElement.TryGetProperty("aggregateRating", out _));

        using var crumbs = JsonDocument.Parse(ProductStructuredData.Breadcrumbs(page, "https://binrahat.pk"));
        var items = crumbs.RootElement.GetProperty("itemListElement");
        Assert.Equal(5, items.GetArrayLength());
        Assert.Equal("https://binrahat.pk/products/heritage-chronograph", items[4].GetProperty("item").GetString());
    }

    [Fact]
    public async Task Index_returns_404_for_an_unknown_product()
    {
        var (controller, _) = CreateController();
        Assert.IsType<NotFoundResult>(await controller.Index("nope", CancellationToken.None));
    }

    [Fact]
    public async Task Index_composes_reviews_related_and_shipping()
    {
        var (controller, _) = CreateController();
        var view = Assert.IsType<ViewResult>(await controller.Index("heritage-chronograph", CancellationToken.None));
        var page = Assert.IsType<ProductPageViewModel>(view.Model);

        Assert.Equal(4, page.Reviews.TotalCount);
        Assert.Single(page.Related);
        Assert.Equal("/products/steel-strap", page.Related[0].Url);
        Assert.Equal("Rs 5,000", page.Shipping.FreeAboveText);
        Assert.Equal("Test User", page.ReviewForm.Name); // signed in: name prefilled
        Assert.False(page.ReviewFormOpen);
    }

    [Fact]
    public async Task Valid_review_is_sent_for_this_product_and_redirects_with_a_toast()
    {
        var (controller, reviews) = CreateController();
        var form = new ProductReviewFormViewModel { ProductId = 999, Name = "Bilal", Email = " b@example.com ", Rating = 4, Title = "Good", Body = "Solid watch, fast delivery." };

        var result = Assert.IsType<RedirectResult>(await controller.Review("heritage-chronograph", form, CancellationToken.None));

        Assert.Equal("/products/heritage-chronograph#reviews", result.Url);
        Assert.Equal(ProductController.ReviewThanks, controller.TempData["Toast"]);
        var sent = Assert.Single(reviews.Created);
        Assert.Equal(7, sent.ProductId); // from the URL's product, not the form
        Assert.Equal("Bilal", sent.ReviewerName);
        Assert.Equal("b@example.com", sent.ReviewerEmail);
        Assert.Equal(4, sent.Rating);
    }

    [Fact]
    public async Task Invalid_review_redisplays_the_page_with_the_form_open()
    {
        var (controller, reviews) = CreateController();
        controller.ModelState.AddModelError("ReviewForm.Rating", "Choose a rating from 1 to 5 stars.");
        var form = new ProductReviewFormViewModel { Name = "Bilal", Body = "Too short" };

        var view = Assert.IsType<ViewResult>(await controller.Review("heritage-chronograph", form, CancellationToken.None));

        Assert.Equal("Index", view.ViewName);
        var page = Assert.IsType<ProductPageViewModel>(view.Model);
        Assert.True(page.ReviewFormOpen);
        Assert.Same(form, page.ReviewForm);
        Assert.Empty(reviews.Created);
    }

    [Fact]
    public async Task Service_rejection_is_shown_as_a_form_error()
    {
        var (controller, reviews) = CreateController();
        reviews.Reject = "Write a few words about the product.";
        var form = new ProductReviewFormViewModel { Name = "Bilal", Rating = 5, Body = "          ok" };

        var view = Assert.IsType<ViewResult>(await controller.Review("heritage-chronograph", form, CancellationToken.None));

        Assert.True(Assert.IsType<ProductPageViewModel>(view.Model).ReviewFormOpen);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors, e => e.ErrorMessage == reviews.Reject);
    }

    // ---- fakes -----------------------------------------------------------------------------------------

    private static (ProductController Controller, FakeReviews Reviews) CreateController()
    {
        var reviews = new FakeReviews(Summary());
        var controller = new ProductController(new FakeProducts(Detail()), reviews, new FakeStore(), new FakeCurrentUser(), TestHelpers.CreateMapper())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        controller.TempData = new TempDataDictionary(controller.HttpContext, new NullTempDataProvider());
        return (controller, reviews);
    }

    private sealed class FakeProducts(ProductDetailDto detail) : IProductService
    {
        public Task<ProductDetailDto?> GetDetailAsync(string slug, CancellationToken ct = default) =>
            Task.FromResult(slug == detail.Slug ? detail : null);

        public Task<IReadOnlyList<ProductCardDto>> GetRelatedAsync(ProductDetailDto product, int take = 4, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<ProductCardDto>>([new() { Id = 8, Name = "Steel Strap", Slug = "steel-strap", Price = 2900 }]);

        public Task<ProductListingDto> GetListingAsync(ProductFilterDto filter, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<PagedResultDto<ProductCardDto>> GetCardsAsync(ProductFilterDto filter, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<SearchSuggestionsDto> GetSuggestionsAsync(string query, int take = 5, CancellationToken ct = default) => throw new NotSupportedException();
    }

    private sealed class FakeReviews(ReviewSummaryDto summary) : IReviewService
    {
        public List<CreateReviewDto> Created { get; } = [];
        public string? Reject { get; set; }

        public Task<ReviewSummaryDto> GetSummaryAsync(int productId, int take = 10, CancellationToken ct = default) => Task.FromResult(summary);

        public Task<ServiceResult> CreateAsync(CreateReviewDto dto, CancellationToken ct = default)
        {
            if (Reject is not null) return Task.FromResult(ServiceResult.Failure(Reject));
            Created.Add(dto);
            return Task.FromResult(ServiceResult.Success());
        }
    }

    private sealed class FakeStore : IStoreSettingService
    {
        public Task<StoreInfoDto> GetStoreInfoAsync(CancellationToken ct = default) =>
            Task.FromResult(new StoreInfoDto { ShippingFlatFee = 250, ShippingFreeAbove = 5000 });

        public Task SetValueAsync(string key, string? value, CancellationToken ct = default) => Task.CompletedTask;
        public Task<ServiceResult> SaveStoreSettingsAsync(BinRahat.Web.Models.DTOs.Settings.StoreSettingsEditDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult> SaveAnnouncementAsync(string? text, CancellationToken ct = default) => throw new NotSupportedException();
    }

    private sealed class NullTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
