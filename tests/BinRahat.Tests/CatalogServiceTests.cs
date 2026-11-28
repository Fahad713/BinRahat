using BinRahat.Web.Data;
using BinRahat.Web.Data.Seed;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Catalog;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace BinRahat.Tests;

/// <summary>Shop listing, filters, facets, search, wishlist and reviews over the sample catalogue.</summary>
public class CatalogServiceTests
{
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

    private static (ProductService Products, WishlistService Wishlist) CreateServices(ApplicationDbContext context, FakeCurrentUser? user = null)
    {
        var productRepo = new ProductRepository(context);
        var wishlist = new WishlistService(new WishlistItemRepository(context), productRepo, user ?? new FakeCurrentUser());
        var products = new ProductService(productRepo, new CategoryRepository(context), wishlist, TestHelpers.CreateMapper());
        return (products, wishlist);
    }

    [Fact]
    public async Task Sample_catalogue_is_seeded_once_with_variants_and_images()
    {
        await using var context = await SeededContextAsync();
        await SampleCatalogSeeder.SeedAsync(context, NullLogger.Instance); // second run adds nothing

        Assert.Equal(25, await context.Products.CountAsync());
        Assert.All(await context.Products.Include(p => p.Images).Include(p => p.Variants).ToListAsync(), p =>
        {
            Assert.Equal(2, p.Images.Count);
            Assert.NotEmpty(p.Variants);
        });
        Assert.Equal(3, await context.HeroSlides.CountAsync());
    }

    [Fact]
    public async Task Category_scope_includes_sub_categories_and_builds_facets()
    {
        await using var context = await SeededContextAsync();
        var (products, _) = CreateServices(context);

        var listing = await products.GetListingAsync(new ProductFilterDto { ScopeCategorySlug = "watches", PageSize = 48 });

        Assert.NotNull(listing.ScopeCategory);
        Assert.Equal(5, listing.Products.TotalCount);
        Assert.All(listing.Facets.Categories, c => Assert.StartsWith("watches-", c.Value));
        Assert.Contains(listing.Facets.Colours, c => c.Value == "Black" && c.Hex == "#222222");
        Assert.True(listing.Facets.PriceMin < listing.Facets.PriceMax);
    }

    [Fact]
    public async Task Colour_filter_does_not_hide_other_colour_options()
    {
        await using var context = await SeededContextAsync();
        var (products, _) = CreateServices(context);

        var listing = await products.GetListingAsync(new ProductFilterDto { Colours = ["Black"], PageSize = 48 });

        Assert.All(listing.Products.Items, p => Assert.Contains(p.Swatches, s => s.Name == "Black"));
        Assert.Contains(listing.Facets.Colours, c => c.Value == "Brown"); // its own group ignores itself
    }

    [Fact]
    public async Task Size_price_and_stock_filters_combine()
    {
        await using var context = await SeededContextAsync();
        var (products, _) = CreateServices(context);

        var result = await products.GetCardsAsync(new ProductFilterDto { Sizes = ["M"], MaxPrice = 8000, InStock = true, PageSize = 48 });

        Assert.NotEmpty(result.Items);
        Assert.All(result.Items, p => { Assert.True(p.Price <= 8000); Assert.True(p.InStock); });
        Assert.DoesNotContain(result.Items, p => p.Slug == "cotton-oxford-shirt"); // sold out
    }

    [Fact]
    public async Task Sizes_are_sorted_clothing_order_then_numbers()
    {
        await using var context = await SeededContextAsync();
        var (products, _) = CreateServices(context);

        var sizes = (await products.GetListingAsync(new ProductFilterDto())).Facets.Sizes.Select(s => s.Value).ToList();

        Assert.True(sizes.IndexOf("XS") < sizes.IndexOf("M"));
        Assert.True(sizes.IndexOf("XL") < sizes.IndexOf("30"));
        Assert.True(sizes.IndexOf("32") < sizes.IndexOf("40"));
    }

    [Fact]
    public async Task Sorting_by_price_and_paging_work()
    {
        await using var context = await SeededContextAsync();
        var (products, _) = CreateServices(context);

        var page1 = await products.GetCardsAsync(new ProductFilterDto { Sort = ProductSort.PriceLowToHigh, PageSize = 10 });
        var page3 = await products.GetCardsAsync(new ProductFilterDto { Sort = ProductSort.PriceLowToHigh, PageSize = 10, Page = 3 });

        Assert.Equal(25, page1.TotalCount);
        Assert.Equal(3, page1.TotalPages);
        Assert.Equal(page1.Items.Select(p => p.Price).OrderBy(p => p), page1.Items.Select(p => p.Price));
        Assert.Equal(5, page3.Items.Count);
        Assert.True(page1.Items[^1].Price <= page3.Items[0].Price);
    }

    [Fact]
    public async Task Search_matches_name_category_and_brand()
    {
        await using var context = await SeededContextAsync();
        var (products, _) = CreateServices(context);

        var byName = await products.GetSuggestionsAsync("Chrono"); // SQL Server ignores case; the in-memory test database does not
        var byBrand = await products.GetCardsAsync(new ProductFilterDto { Query = "Attar House" });
        var tooShort = await products.GetSuggestionsAsync("a");

        Assert.Equal("heritage-chronograph", byName.Products[0].Slug);
        Assert.Contains(byName.Categories, c => c.Slug == "watches-chronograph");
        Assert.Equal(2, byBrand.TotalCount);
        Assert.Empty(tooShort.Products);
    }

    [Fact]
    public async Task Detail_fills_variant_prices_and_related_excludes_itself()
    {
        await using var context = await SeededContextAsync();
        var (products, _) = CreateServices(context);

        var detail = await products.GetDetailAsync("heritage-chronograph");
        Assert.NotNull(detail);
        Assert.Equal(2, detail.Options.Count);
        Assert.All(detail.Variants, v => { Assert.Equal(42900, v.Price); Assert.Equal(48500, v.CompareAtPrice); Assert.Equal(2, v.OptionValueIds.Count); });
        Assert.Contains(detail.Variants, v => v.Title.EndsWith("XL") && v.StockQuantity == 0);

        var related = await products.GetRelatedAsync(detail);
        Assert.Equal(4, related.Count);
        Assert.DoesNotContain(related, r => r.Id == detail.Id);
        Assert.Null(await products.GetDetailAsync("does-not-exist"));
    }

    [Fact]
    public async Task Wishlist_toggle_soft_deletes_and_restores_and_marks_cards()
    {
        await using var context = await SeededContextAsync();
        var (products, wishlist) = CreateServices(context);
        var productId = (await context.Products.FirstAsync(p => p.Slug == "linen-overshirt")).Id;

        Assert.True((await wishlist.ToggleAsync(productId)).Data);
        Assert.False((await wishlist.ToggleAsync(productId)).Data);
        Assert.True((await wishlist.ToggleAsync(productId)).Data);

        Assert.Equal(1, await context.WishlistItems.CountAsync()); // one row, never hard-deleted
        var cards = await CreateServices(context).Products.GetCardsAsync(new ProductFilterDto { Query = "Linen Overshirt" });
        Assert.True(cards.Items.Single().IsWishlisted);
    }

    [Fact]
    public async Task Reviews_summary_counts_only_approved_and_new_reviews_wait_for_approval()
    {
        await using var context = await SeededContextAsync();
        var mapper = TestHelpers.CreateMapper();
        var service = new ReviewService(new ReviewRepository(context), new ProductRepository(context), new FakeCurrentUser(), mapper);
        var product = await context.Products.FirstAsync(p => p.Slug == "heritage-chronograph");

        var before = await service.GetSummaryAsync(product.Id);
        var created = await service.CreateAsync(new CreateReviewDto { ProductId = product.Id, ReviewerName = "Test", Rating = 1, Body = "Not for me, sadly." });
        var after = await service.GetSummaryAsync(product.Id);
        var invalid = await service.CreateAsync(new CreateReviewDto { ProductId = product.Id, ReviewerName = "Test", Rating = 6, Body = "Out of range rating" });

        Assert.True(before.TotalCount > 0);
        Assert.Equal(before.TotalCount, before.StarCounts.Sum());
        Assert.True(created.Succeeded);
        Assert.Equal(before.TotalCount, after.TotalCount);
        Assert.False(invalid.Succeeded);
    }

    [Theory]
    [InlineData(42900, "Rs 42,900")]
    [InlineData(999.5, "Rs 1,000")]
    [InlineData(0, "Rs 0")]
    public void Money_is_formatted_in_rupees(decimal amount, string expected) =>
        Assert.Equal(expected, MoneyFormatter.Format(amount));

    [Fact]
    public void Discount_percent_is_rounded_and_zero_when_not_on_sale()
    {
        Assert.Equal(12, MoneyFormatter.DiscountPercent(42900, 48500));
        Assert.Equal(0, MoneyFormatter.DiscountPercent(5000, null));
        Assert.Equal(0, MoneyFormatter.DiscountPercent(5000, 4000));
    }
}
