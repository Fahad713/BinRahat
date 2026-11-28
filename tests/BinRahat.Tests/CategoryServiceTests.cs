using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Catalog;
using Microsoft.Extensions.Caching.Memory;

namespace BinRahat.Tests;

public class CategoryServiceTests
{
    private static (CategoryService Service, BinRahat.Web.Data.ApplicationDbContext Context) Create()
    {
        var context = TestHelpers.CreateContext();
        var service = new CategoryService(new CategoryRepository(context), TestHelpers.CreateMapper(), new MemoryCache(new MemoryCacheOptions()));
        return (service, context);
    }

    [Fact]
    public async Task Create_generates_a_slug_and_rejects_duplicates()
    {
        var (service, context) = Create();
        await using var _ = context;

        var first = await service.CreateAsync(new CreateCategoryDto { Name = "Men's Kurtas & Shawls" });
        var second = await service.CreateAsync(new CreateCategoryDto { Name = "Men's Kurtas & Shawls" });

        Assert.True(first.Succeeded);
        Assert.Equal("mens-kurtas-shawls", first.Data!.Slug);
        Assert.False(second.Succeeded);
    }

    [Fact]
    public async Task Patch_with_null_fields_keeps_existing_values()
    {
        var (service, context) = Create();
        await using var _ = context;
        var created = await service.CreateAsync(new CreateCategoryDto { Name = "Watches", Description = "Fine watches", SortOrder = 2 });

        var patched = await service.PatchAsync(created.Data!.Id, new PatchCategoryDto { Name = "Timepieces" });

        Assert.True(patched.Succeeded);
        Assert.Equal("Timepieces", patched.Data!.Name);
        Assert.Equal("Fine watches", patched.Data.Description);
        Assert.Equal(2, patched.Data.SortOrder);
        Assert.Equal("watches", patched.Data.Slug);
    }

    [Fact]
    public async Task Menu_contains_parents_with_children_and_skips_inactive()
    {
        var (service, context) = Create();
        await using var _ = context;
        var men = await service.CreateAsync(new CreateCategoryDto { Name = "Men" });
        await service.CreateAsync(new CreateCategoryDto { Name = "Shirts", ParentCategoryId = men.Data!.Id });
        var old = await service.CreateAsync(new CreateCategoryDto { Name = "Old range" });
        await service.DeleteAsync(old.Data!.Id);

        var menu = await service.GetMenuAsync();

        var item = Assert.Single(menu);
        Assert.Equal("Men", item.Name);
        Assert.Equal("Shirts", Assert.Single(item.SubCategories).Name);
    }

    [Fact]
    public async Task Cannot_delete_a_category_that_has_sub_categories()
    {
        var (service, context) = Create();
        await using var _ = context;
        var men = await service.CreateAsync(new CreateCategoryDto { Name = "Men" });
        await service.CreateAsync(new CreateCategoryDto { Name = "Shirts", ParentCategoryId = men.Data!.Id });

        var result = await service.DeleteAsync(men.Data.Id);

        Assert.False(result.Succeeded);
    }
}
