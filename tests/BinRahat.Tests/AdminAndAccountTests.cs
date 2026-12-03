using BinRahat.Web.Data;
using BinRahat.Web.Data.Configuration;
using BinRahat.Web.Models.DTOs.Address;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.DiscountCode;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Admin.Catalog;
using BinRahat.Web.Services.Admin.Marketing;
using BinRahat.Web.Services.Catalog;
using BinRahat.Web.Services.Customers;
using BinRahat.Web.Services.Interfaces;
using BinRahat.Web.Services.Media;
using BinRahat.Web.Services.Settings;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace BinRahat.Tests;

/// <summary>Phase 5: product editor rules, option text, addresses, discount codes, saved settings and uploads.</summary>
public class AdminAndAccountTests
{
    // ---------- Option text ----------
    [Fact]
    public void Option_text_reads_values_colours_and_reports_mistakes()
    {
        var (options, errors) = OptionTextParser.ParseOptions("Size: S, M, m, L\nColour: Black #1c1a18, Tan #B38F55");
        Assert.Empty(errors);
        Assert.Equal(["S", "M", "L"], options[0].Values.Select(v => v.Value));      // duplicate "m" dropped
        Assert.Equal("#1C1A18", options[1].Values[0].ColorHex);
        Assert.Equal("Size: S, M, L\nColour: Black #1C1A18, Tan #B38F55", OptionTextParser.FormatOptions(options));

        var (_, bad) = OptionTextParser.ParseOptions("Size S M L");
        Assert.Single(bad);
    }

    // ---------- Product editor ----------
    private static async Task<(ApplicationDbContext Db, ProductAdminService Service, int CategoryId)> ProductSetupAsync()
    {
        var db = TestHelpers.CreateContext();
        var category = new Category { Name = "Shirts", Slug = "shirts" };
        db.Categories.Add(category);
        await db.SaveChangesAsync();

        var service = new ProductAdminService(new ProductRepository(db), new CategoryRepository(db), new BrandRepository(db),
            new NoMedia(), TestHelpers.CreateMapper(), NullLogger<ProductAdminService>.Instance);
        return (db, service, category.Id);
    }

    [Fact]
    public async Task New_product_gets_one_default_variant_with_its_stock()
    {
        var (db, service, categoryId) = await ProductSetupAsync();
        var created = await service.CreateAsync(new ProductEditDto { Name = "Linen Shirt", Sku = "br-shirt-1", CategoryId = categoryId, Price = 4500, InitialStock = 7 });

        Assert.True(created.Succeeded);
        var variant = Assert.Single(db.ProductVariants);
        Assert.Equal(("BR-SHIRT-1", "Default", 7, true), (variant.Sku, variant.Title, variant.StockQuantity, variant.IsDefault));
        Assert.Equal("linen-shirt", db.Products.Single().Slug);
    }

    [Fact]
    public async Task Product_rules_reject_bad_prices_and_duplicate_skus()
    {
        var (_, service, categoryId) = await ProductSetupAsync();
        await service.CreateAsync(new ProductEditDto { Name = "A", Sku = "SKU1", CategoryId = categoryId, Price = 100 });

        var result = await service.CreateAsync(new ProductEditDto { Name = "B", Sku = "sku1", CategoryId = categoryId, Price = 100, CompareAtPrice = 90 });
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Contains("SKU SKU1"));
        Assert.Contains(result.Errors, e => e.Contains("was"));
    }

    [Fact]
    public async Task Options_build_a_variant_per_combination_and_keep_existing_stock()
    {
        var (db, service, categoryId) = await ProductSetupAsync();
        var id = (await service.CreateAsync(new ProductEditDto { Name = "Polo", Sku = "POLO", CategoryId = categoryId, Price = 3000, InitialStock = 5 })).Data;

        var first = await service.SaveOptionsAsync(id, "Size: S, M\nColour: Black #000000, Tan");
        Assert.True(first.Succeeded);
        Assert.Equal(4, first.Data);
        var active = db.ProductVariants.AsNoTracking().Where(v => v.ProductId == id && v.IsActive).ToList();
        Assert.Equal(4, active.Count);
        Assert.Contains(active, v => v.Title == "S / Black" && v.Sku == "POLO-S-BLACK" && v.IsDefault);
        Assert.False(db.ProductVariants.AsNoTracking().Single(v => v.Title == "Default").IsActive);  // kept, not deleted

        // Give one variant stock, then add a size: the old combinations keep their stock.
        var sBlack = active.Single(v => v.Title == "S / Black");
        var detail = await service.GetAsync(id);
        var rows = detail!.Variants.Where(v => v.IsActive)
            .Select(v => new ProductVariantUpdateDto { Id = v.Id, Sku = v.Sku, StockQuantity = v.Id == sBlack.Id ? 9 : 0, LowStockThreshold = 2 }).ToList();
        Assert.True((await service.SaveVariantsAsync(id, rows)).Succeeded);

        var second = await service.SaveOptionsAsync(id, "Size: S, M, L\nColour: Black #000000, Tan");
        Assert.Equal(2, second.Data);
        Assert.Equal(9, db.ProductVariants.AsNoTracking().Single(v => v.Id == sBlack.Id).StockQuantity);

        // No options again: back to the single default variant.
        var none = await service.SaveOptionsAsync(id, "");
        Assert.True(none.Succeeded);
        var single = Assert.Single(db.ProductVariants.AsNoTracking().Where(v => v.ProductId == id && v.IsActive));
        Assert.Equal("Default", single.Title);
        Assert.Equal(5, single.StockQuantity);
    }

    [Fact]
    public async Task Variant_skus_must_be_unique()
    {
        var (_, service, categoryId) = await ProductSetupAsync();
        var id = (await service.CreateAsync(new ProductEditDto { Name = "Belt", Sku = "BELT", CategoryId = categoryId, Price = 2000 })).Data;
        await service.SaveOptionsAsync(id, "Size: 32, 34");
        var variants = (await service.GetAsync(id))!.Variants.Where(v => v.IsActive).ToList();

        var result = await service.SaveVariantsAsync(id, variants.Select(v => new ProductVariantUpdateDto { Id = v.Id, Sku = "SAME", StockQuantity = 1 }).ToList());
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Contains("used twice"));
    }

    // ---------- Discount codes ----------
    [Fact]
    public async Task Discount_codes_are_upper_case_unique_and_sensible()
    {
        var db = TestHelpers.CreateContext();
        var service = new DiscountCodeAdminService(new DiscountCodeRepository(db), TestHelpers.CreateMapper());

        var ok = await service.CreateAsync(new DiscountCodeEditDto { Code = " eid 20 ", Type = DiscountType.Percentage, Value = 20 });
        Assert.True(ok.Succeeded);
        Assert.Equal("EID20", db.DiscountCodes.Single().Code);

        var duplicate = await service.CreateAsync(new DiscountCodeEditDto { Code = "eid20", Type = DiscountType.FixedAmount, Value = 500 });
        Assert.Contains(duplicate.Errors, e => e.Contains("already exists"));

        var tooMuch = await service.CreateAsync(new DiscountCodeEditDto { Code = "BIG", Type = DiscountType.Percentage, Value = 150 });
        Assert.Contains(tooMuch.Errors, e => e.Contains("100"));

        var dates = await service.CreateAsync(new DiscountCodeEditDto { Code = "LATE", Type = DiscountType.FixedAmount, Value = 100, StartsAt = DateTime.UtcNow, EndsAt = DateTime.UtcNow.AddDays(-1) });
        Assert.Contains(dates.Errors, e => e.Contains("end date"));

        // Soft delete only.
        var id = db.DiscountCodes.Single().Id;
        await service.SetActiveAsync(id, false);
        Assert.False(db.DiscountCodes.AsNoTracking().Single().IsActive);
        var deactivated = await service.GetPageAsync(new ListQueryDto { Status = ListStatusFilter.Inactive });
        Assert.Single(deactivated.Items);
    }

    // ---------- Addresses ----------
    [Fact]
    public async Task First_address_is_the_default_and_only_one_stays_default()
    {
        var db = TestHelpers.CreateContext();
        var service = new AddressService(new AddressRepository(db), new FakeCurrentUser(), TestHelpers.CreateMapper());
        AddressEditDto Home(string city, bool isDefault = false) =>
            new() { FullName = "Ali Raza", Phone = "0300 1234567", AddressLine1 = "House 1, Street 2", City = city, IsDefault = isDefault };

        var first = await service.CreateAsync(Home("Lahore"));
        var second = await service.CreateAsync(Home("Karachi"));
        Assert.True(first.Succeeded && second.Succeeded);
        Assert.Equal("Lahore", (await service.GetDefaultAsync())!.City);
        Assert.Equal("923001234567", db.Addresses.First().Phone);

        await service.SetDefaultAsync(second.Data);
        Assert.Equal("Karachi", (await service.GetDefaultAsync())!.City);
        Assert.Single(db.Addresses.AsNoTracking(), a => a.IsDefault);

        // Removing the default hands it to the other address; nothing is deleted.
        await service.DeleteAsync(second.Data);
        Assert.Equal("Lahore", (await service.GetDefaultAsync())!.City);
        Assert.Equal(2, db.Addresses.Count());

        var bad = await service.CreateAsync(new AddressEditDto { FullName = "", Phone = "123", AddressLine1 = "x", City = "" });
        Assert.True(bad.Errors.Count >= 3);
    }

    // ---------- Payment, email and SMS settings ----------
    [Fact]
    public async Task Saved_settings_override_configuration_and_secrets_are_encrypted()
    {
        var db = TestHelpers.CreateContext();
        var source = new StoreConfigurationSource();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Email:Host"] = "smtp.gmail.com", ["Email:Enabled"] = "false" })
            .Add(source)
            .Build();
        var service = new IntegrationSettingsService(new StoreSettingRepository(db), source.Provider, configuration,
            new EphemeralDataProtectionProvider(), NullLogger<IntegrationSettingsService>.Instance);

        var result = await service.SaveAsync("messages", new Dictionary<string, string?>
        {
            ["Email:Host"] = "smtp.example.com",
            ["Email:Password"] = "app-password-123",
            ["Email:Port"] = "587",
            ["Sms:Provider"] = "LogOnly"
        });

        Assert.True(result.Succeeded, string.Join(" ", result.Errors));
        Assert.Equal("smtp.example.com", configuration["Email:Host"]);
        Assert.Equal("app-password-123", configuration["Email:Password"]);
        var stored = db.StoreSettings.Single(s => s.Key == "Email:Password");
        Assert.True(stored.IsSecret);
        Assert.NotEqual("app-password-123", stored.Value);

        // The page never sends a secret back, only that one is saved.
        var page = await service.GetAsync("messages");
        var password = page!.Fields.Single(f => f.Key == "Email:Password");
        Assert.Null(password.Value);
        Assert.True(password.IsSet);

        // An empty secret keeps the saved one; real email needs a username and from address.
        var incomplete = await service.SaveAsync("messages", new Dictionary<string, string?> { ["Email:Enabled"] = "true", ["Sms:Provider"] = "LogOnly" });
        Assert.False(incomplete.Succeeded);
        Assert.Equal("app-password-123", configuration["Email:Password"]);
    }

    // ---------- Uploads ----------
    [Fact]
    public void Only_real_images_are_accepted()
    {
        Assert.Equal(".jpg", LocalMediaService.DetectExtension([0xFF, 0xD8, 0xFF, 0xE0]));
        Assert.Equal(".png", LocalMediaService.DetectExtension([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]));
        Assert.Equal(".webp", LocalMediaService.DetectExtension("RIFF\0\0\0\0WEBP"u8));
        Assert.Null(LocalMediaService.DetectExtension("<script>alert(1)</script>"u8));
    }

    private sealed class NoMedia : IMediaService
    {
        public Task<ServiceResult<string>> SaveImageAsync(Stream content, string fileName, long length, string folder, CancellationToken ct = default) =>
            Task.FromResult(ServiceResult<string>.Success($"/uploads/{folder}/{fileName}"));
    }
}
