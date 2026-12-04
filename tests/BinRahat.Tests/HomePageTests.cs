using BinRahat.Web.Controllers;
using BinRahat.Web.Mapping;
using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Home;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Tests;

public class HomePageTests
{
    [Fact]
    public async Task Index_builds_every_section_and_drops_empty_tabs()
    {
        var products = new FakeProductService();
        var controller = new HomeController(new FakeHomeContent(), products, new FakeCategories(), TestHelpers.CreateMapper());

        var result = Assert.IsType<ViewResult>(await controller.Index(CancellationToken.None));
        var model = Assert.IsType<HomeIndexViewModel>(result.Model);

        Assert.Equal(2, model.Slides.Count);
        Assert.Equal("/shop", model.Slides[1].ButtonUrl); // empty button link falls back to the shop

        // The sale tab has no products, so it is hidden.
        Assert.Equal(["new", "best"], model.Tabs.Select(t => t.Key));
        Assert.Equal("Rs 4,500", model.Tabs[0].Products[0].PriceText);
        Assert.All(products.Filters, f => Assert.Equal(HomeController.ProductsPerTab, f.PageSize));
        Assert.Contains(products.Filters, f => f.NewArrivalsOnly);
        Assert.Contains(products.Filters, f => f.FeaturedOnly);
        Assert.Contains(products.Filters, f => f.OnSaleOnly);

        // Only top-level menu categories, with their image or the placeholder.
        Assert.Equal(["Men", "Watches"], model.Categories.Select(c => c.Name));
        Assert.Equal("/shop/men", model.Categories[0].Url);
        Assert.Equal(CatalogViewProfile.PlaceholderImage, model.Categories[1].ImageUrl);

        Assert.Equal("S", model.Testimonials[0].Initial);
        Assert.Equal("Karachi", model.Testimonials[0].City);
        Assert.Equal(5m, model.Testimonials[0].Rating);

        Assert.Equal("/shop?brand=indus-time", model.Brands[0].Url);
    }

    [Fact]
    public void Testimonial_rating_is_kept_between_0_and_5()
    {
        var vm = TestHelpers.CreateMapper().Map<TestimonialViewModel>(new TestimonialDto { CustomerName = "ali", Rating = 9, Quote = "Great" });
        Assert.Equal(5m, vm.Rating);
        Assert.Equal("A", vm.Initial);
    }

    private sealed class FakeHomeContent : IHomeContentService
    {
        public Task<IReadOnlyList<HeroSlideDto>> GetHeroSlidesAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<HeroSlideDto>>(
            [
                new() { Id = 1, Eyebrow = "New season", HeadingFilled = "Time", HeadingOutlined = "well kept", ImageUrl = "/a.svg", ButtonText = "Shop", ButtonUrl = "/shop/watches" },
                new() { Id = 2, Eyebrow = "Linen", HeadingFilled = "Light", HeadingOutlined = "layers", ImageUrl = "/b.svg", ButtonText = "Shop", ButtonUrl = "" }
            ]);

        public Task<IReadOnlyList<TestimonialDto>> GetTestimonialsAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<TestimonialDto>>([new() { CustomerName = "Sana K.", Location = "Karachi", Rating = 5, Quote = "Lovely" }]);

        public Task<IReadOnlyList<BrandDto>> GetHomeBrandsAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<BrandDto>>([new() { Name = "Indus Time", Slug = "indus-time", LogoUrl = "/l.svg" }]);
    }

    private sealed class FakeCategories : ICategoryService
    {
        public Task<IReadOnlyList<CategoryDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<CategoryDto>>(
            [
                new() { Id = 1, Name = "Men", Slug = "men", ImageUrl = "/men.svg", ShowInMenu = true, IsActive = true },
                new() { Id = 2, Name = "Shirts", Slug = "men-shirts", ParentCategoryId = 1, ShowInMenu = true, IsActive = true },
                new() { Id = 3, Name = "Watches", Slug = "watches", ShowInMenu = true, IsActive = true },
                new() { Id = 4, Name = "Hidden", Slug = "hidden", ShowInMenu = false, IsActive = true }
            ]);

        public async Task<IReadOnlyList<CategoryDto>> GetTopLevelAsync(CancellationToken ct = default) =>
            (await GetAllAsync(ct: ct)).Where(c => c.ParentCategoryId is null && c.ShowInMenu).ToList();

        public Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult> RestoreAsync(int id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CategoryAdminDto>> GetAdminTreeAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CategoryMenuItemDto>> GetMenuAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult<CategoryDto>> UpdateAsync(UpdateCategoryDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult<CategoryDto>> PatchAsync(int id, PatchCategoryDto dto, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default) => throw new NotSupportedException();
    }

    private sealed class FakeProductService : IProductService
    {
        public List<ProductFilterDto> Filters { get; } = [];

        public Task<PagedResultDto<ProductCardDto>> GetCardsAsync(ProductFilterDto filter, CancellationToken ct = default)
        {
            Filters.Add(filter);
            var items = filter.OnSaleOnly
                ? new List<ProductCardDto>()
                : [new ProductCardDto { Id = 1, Name = "Linen overshirt", Slug = "linen-overshirt", Price = 4500 }];
            return Task.FromResult(new PagedResultDto<ProductCardDto> { Items = items, PageSize = filter.PageSize, TotalCount = items.Count });
        }

        public Task<ProductListingDto> GetListingAsync(ProductFilterDto filter, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ProductDetailDto?> GetDetailAsync(string slug, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<ProductCardDto>> GetRelatedAsync(ProductDetailDto product, int take = 4, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<SearchSuggestionsDto> GetSuggestionsAsync(string query, int take = 5, CancellationToken ct = default) => throw new NotSupportedException();
    }
}
