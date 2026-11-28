using AutoMapper;
using BinRahat.Web.Controllers;
using BinRahat.Web.Data;
using BinRahat.Web.Data.Seed;
using BinRahat.Web.Mapping;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.ViewModels.Search;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Catalog;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Customers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace BinRahat.Tests;

/// <summary>Shop / category / search pages: query-string mapping, links, pager and the thin controllers.</summary>
public class ShopPageTests
{
    private readonly IMapper _mapper = TestHelpers.CreateMapper();

    // ---------- Query string ↔ filter ----------

    [Fact]
    public void Shop_query_maps_to_filter_with_url_values()
    {
        var query = new ShopQueryModel
        {
            Category = ["men"], Brand = ["indus-time"], Size = ["M", "L"], Colour = ["Black"],
            Min = 2000, Max = 9000, Stock = ["in"], Sale = "1", New = "1", Sort = "price-desc", Page = 2
        };

        var filter = _mapper.Map<ProductFilterDto>(query);

        Assert.Equal(["men"], filter.Categories);
        Assert.Equal(["indus-time"], filter.Brands);
        Assert.Equal(["M", "L"], filter.Sizes);
        Assert.Equal(["Black"], filter.Colours);
        Assert.Equal(2000, filter.MinPrice);
        Assert.Equal(9000, filter.MaxPrice);
        Assert.True(filter.InStock);
        Assert.True(filter.OnSaleOnly);
        Assert.True(filter.NewArrivalsOnly);
        Assert.Equal(ProductSort.PriceHighToLow, filter.Sort);
        Assert.Equal(2, filter.Page);
        Assert.Equal(ShopViewProfile.PageSize, filter.PageSize);
        Assert.Null(filter.ScopeCategorySlug);
    }

    [Theory]
    [InlineData(null, ProductSort.Featured)]
    [InlineData("nonsense", ProductSort.Featured)]
    [InlineData("relevance", ProductSort.Featured)] // search-only sort is not offered on the shop
    [InlineData("NEWEST", ProductSort.Newest)]
    [InlineData("price-asc", ProductSort.PriceLowToHigh)]
    [InlineData("top-rated", ProductSort.TopRated)]
    [InlineData("name", ProductSort.NameAToZ)]
    public void Shop_sort_values_map_to_sorts(string? value, ProductSort expected) =>
        Assert.Equal(expected, _mapper.Map<ProductFilterDto>(new ShopQueryModel { Sort = value }).Sort);

    [Theory]
    [InlineData(new string[0], null)]
    [InlineData(new[] { "in" }, true)]
    [InlineData(new[] { "out" }, false)]
    [InlineData(new[] { "in", "out" }, null)]
    public void Stock_values_map_to_in_stock(string[] values, bool? expected) =>
        Assert.Equal(expected, ShopViewProfile.StockFromUrl(values));

    [Fact]
    public void Filter_maps_back_to_a_clean_url()
    {
        var filter = new ProductFilterDto
        {
            Colours = ["Black", "Navy Blue"], MinPrice = 2500, InStock = false, OnSaleOnly = true,
            Sort = ProductSort.PriceLowToHigh, Page = 3
        };

        var query = _mapper.Map<ShopQueryModel>(filter);

        Assert.Equal("/shop/watches?colour=Black&colour=Navy%20Blue&min=2500&stock=out&sale=1&sort=price-asc&page=3",
            query.ToUrl("/shop/watches", query.Page));
        Assert.Equal("/shop", new ShopQueryModel { Sort = "featured" }.ToUrl("/shop", 1));
    }

    [Fact]
    public void Pager_shows_first_last_and_neighbours_with_gaps()
    {
        var pager = PagerViewModel.Create(5, 9, n => $"/shop?page={n}");

        Assert.Equal("/shop?page=4", pager.PreviousUrl);
        Assert.Equal("/shop?page=6", pager.NextUrl);
        Assert.Equal("1 … 4 5 6 … 9", string.Join(" ", pager.Links.Select(l => l.IsGap ? "…" : l.Number.ToString())));
        Assert.True(pager.Links.Single(l => l.Number == 5).IsCurrent);

        var small = PagerViewModel.Create(1, 3, n => $"?page={n}");
        Assert.Null(small.PreviousUrl);
        Assert.Equal([1, 2, 3], small.Links.Select(l => l.Number));
        Assert.Empty(PagerViewModel.Create(1, 1, n => "").Links);
    }

    // ---------- Controllers over the sample catalogue ----------

    [Fact]
    public async Task Shop_page_lists_products_with_facets_tiles_and_chips()
    {
        await using var context = await SeededContextAsync();
        var controller = CreateShopController(context);

        var result = await controller.Index(new ShopQueryModel { Size = ["M"], Sale = "1" }, CancellationToken.None);

        var model = Assert.IsType<ShopPageViewModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal("The Collection", model.Heading);
        Assert.True(model.IsAllProducts);
        Assert.Equal(4, model.CategoryTiles.Count);
        Assert.All(model.Products, p => Assert.True(p.IsOnSale));
        Assert.Contains(model.Facets.Sizes, s => s.Value == "M" && s.IsSelected);
        Assert.Equal(["Size: M", "On sale"], model.ActiveFilters.Select(c => c.Label));
        Assert.Equal("/shop?sale=1", model.ActiveFilters[0].RemoveUrl);
        Assert.Equal("/shop?size=M", model.ActiveFilters[1].RemoveUrl);
    }

    [Fact]
    public async Task Category_page_has_breadcrumbs_and_pages()
    {
        await using var context = await SeededContextAsync();
        var controller = CreateShopController(context);

        var result = await controller.Category("watches-chronograph", new ShopQueryModel(), CancellationToken.None);

        var model = Assert.IsType<ShopPageViewModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal("Chronograph", model.Heading);
        Assert.Equal("/shop/watches-chronograph", model.BasePath);
        Assert.Equal(["Home", "Shop", "Watches", "Chronograph"], model.Breadcrumbs.Select(b => b.Name));
        Assert.Empty(model.CategoryTiles);
        Assert.Contains("Chronograph", model.MetaTitle);

        var all = await controller.Index(new ShopQueryModel { Page = 2 }, CancellationToken.None);
        var page2 = Assert.IsType<ShopPageViewModel>(Assert.IsType<ViewResult>(all).Model);
        Assert.Equal(13, page2.FirstItem);
        Assert.Equal("/shop", page2.Pager.PreviousUrl);
        Assert.Equal("/shop?page=3", page2.Pager.NextUrl);
    }

    [Fact]
    public async Task Unknown_category_or_empty_page_is_404()
    {
        await using var context = await SeededContextAsync();
        var controller = CreateShopController(context);

        Assert.IsType<NotFoundResult>(await controller.Category("no-such-thing", new ShopQueryModel(), CancellationToken.None));
        Assert.IsType<NotFoundResult>(await controller.Index(new ShopQueryModel { Page = 40 }, CancellationToken.None));
    }

    [Fact]
    public async Task Search_page_and_suggestions()
    {
        await using var context = await SeededContextAsync();
        var controller = new SearchController(CreateProductService(context), _mapper);

        var page = await controller.Index(new SearchQueryModel { Q = "  Watch ", Sort = "price-asc" }, CancellationToken.None);
        var model = Assert.IsType<SearchPageViewModel>(Assert.IsType<ViewResult>(page).Model);
        Assert.Equal("Watch", model.Query); // in-memory matching is case-sensitive, SQL Server is not
        Assert.Equal("price-asc", model.Sort);
        Assert.True(model.TotalCount > 0);
        Assert.Equal(model.Products.OrderBy(p => p.Price).Select(p => p.Id), model.Products.Select(p => p.Id));
        Assert.Contains(model.Categories, c => c.Url == "/shop/watches");

        var json = Assert.IsType<JsonResult>(await controller.Suggest("watch", CancellationToken.None));
        var suggestions = Assert.IsType<SearchSuggestionsViewModel>(json.Value);
        Assert.NotEmpty(suggestions.Products);
        Assert.All(suggestions.Products, p => Assert.StartsWith("/products/", p.Url));
        Assert.All(suggestions.Products, p => Assert.StartsWith("Rs ", p.Price));
        Assert.Equal("/search?q=watch", suggestions.SeeAllUrl);

        var empty = Assert.IsType<SearchSuggestionsViewModel>(Assert.IsType<JsonResult>(await controller.Suggest("w", CancellationToken.None)).Value);
        Assert.Empty(empty.Products);
    }

    // ---------- helpers ----------

    private ShopController CreateShopController(ApplicationDbContext context) =>
        new(CreateProductService(context),
            new CategoryService(new CategoryRepository(context), _mapper, new MemoryCache(new MemoryCacheOptions())),
            _mapper);

    private ProductService CreateProductService(ApplicationDbContext context)
    {
        var productRepo = new ProductRepository(context);
        var wishlist = new WishlistService(new WishlistItemRepository(context), productRepo, new FakeCurrentUser());
        return new ProductService(productRepo, new CategoryRepository(context), wishlist, _mapper);
    }

    private static async Task<ApplicationDbContext> SeededContextAsync()
    {
        var context = TestHelpers.CreateContext();
        var sort = 0;
        foreach (var (name, children) in new[]
                 {
                     ("Men", new[] { "Shirts and tops", "Trousers", "Outerwear", "Footwear" }),
                     ("Women", new[] { "Dresses", "Kurtas", "Shawls", "Footwear" }),
                     ("Watches", new[] { "Automatic", "Chronograph", "Dress watches", "Straps" }),
                     ("Accessories", new[] { "Leather goods", "Belts", "Fragrance", "Gift sets" })
                 })
        {
            var parentSlug = SlugHelper.Generate(name);
            var parent = new Category { Name = name, Slug = parentSlug, SortOrder = sort++ };
            foreach (var child in children)
                parent.SubCategories.Add(new Category { Name = child, Slug = $"{parentSlug}-{SlugHelper.Generate(child)}" });
            context.Categories.Add(parent);
        }
        await context.SaveChangesAsync();
        await SampleCatalogSeeder.SeedAsync(context, NullLogger.Instance);
        return context;
    }
}
