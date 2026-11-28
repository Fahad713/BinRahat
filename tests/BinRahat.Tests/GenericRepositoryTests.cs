using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Tests;

public class GenericRepositoryTests
{
    [Fact]
    public async Task Post_fills_audit_columns()
    {
        await using var context = TestHelpers.CreateContext();
        var repo = new GenericRepository<Category>(context);

        var category = await repo.PostAsync(new Category { Name = "Men", Slug = "men" });

        Assert.True(category.Id > 0);
        Assert.True(category.IsActive);
        Assert.Equal("tester@binrahat.local", category.CreatedBy);
        Assert.NotEqual(default, category.CreatedAt);
        Assert.Null(category.UpdatedAt);
    }

    [Fact]
    public async Task Patch_changes_only_the_given_fields_and_sets_updated_columns()
    {
        await using var context = TestHelpers.CreateContext();
        var repo = new GenericRepository<Category>(context);
        var category = await repo.PostAsync(new Category { Name = "Men", Slug = "men", Description = "Original", SortOrder = 3 });

        await repo.PatchAsync(category.Id, c => c.Name = "Menswear");

        var saved = await repo.GetByIdAsync(category.Id);
        Assert.Equal("Menswear", saved!.Name);
        Assert.Equal("Original", saved.Description);
        Assert.Equal(3, saved.SortOrder);
        Assert.Equal("tester@binrahat.local", saved.UpdatedBy);
        Assert.NotNull(saved.UpdatedAt);
    }

    [Fact]
    public async Task Put_replaces_the_row_but_keeps_created_columns()
    {
        await using var context = TestHelpers.CreateContext();
        var repo = new GenericRepository<Category>(context);
        var original = await repo.PostAsync(new Category { Name = "Men", Slug = "men", Description = "Original" });
        var createdAt = original.CreatedAt;
        context.ChangeTracker.Clear();

        await repo.PutAsync(new Category { Id = original.Id, Name = "Men", Slug = "men", Description = null, IsActive = true });
        context.ChangeTracker.Clear();

        var saved = await repo.GetByIdAsync(original.Id);
        Assert.Null(saved!.Description);
        Assert.Equal(createdAt, saved.CreatedAt);
        Assert.Equal("tester@binrahat.local", saved.CreatedBy);
    }

    [Fact]
    public async Task Delete_is_soft_and_hides_the_row_from_normal_reads()
    {
        await using var context = TestHelpers.CreateContext();
        var repo = new GenericRepository<Category>(context);
        var category = await repo.PostAsync(new Category { Name = "Men", Slug = "men" });

        Assert.True(await repo.DeleteAsync(category.Id));

        Assert.Null(await repo.GetByIdAsync(category.Id));
        Assert.Empty(await repo.GetAllAsync());
        var stillThere = await repo.GetByIdAsync(category.Id, includeInactive: true);
        Assert.NotNull(stillThere);
        Assert.False(stillThere!.IsActive);
    }

    [Fact]
    public async Task A_hard_remove_is_turned_into_a_soft_delete()
    {
        await using var context = TestHelpers.CreateContext();
        var category = new Category { Name = "Men", Slug = "men" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        context.Categories.Remove(category);
        await context.SaveChangesAsync();

        var row = await context.Categories.AsNoTracking().SingleAsync();
        Assert.False(row.IsActive);
    }

    [Fact]
    public async Task Restore_reactivates_a_deleted_row()
    {
        await using var context = TestHelpers.CreateContext();
        var repo = new GenericRepository<Category>(context);
        var category = await repo.PostAsync(new Category { Name = "Men", Slug = "men" });
        await repo.DeleteAsync(category.Id);

        Assert.True(await repo.RestoreAsync(category.Id));
        Assert.NotNull(await repo.GetByIdAsync(category.Id));
    }
}
