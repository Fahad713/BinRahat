using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Data.Seed;

/// <summary>
/// Runs on startup: applies migrations, then adds the roles, the first admin, default store
/// settings and the starting categories. Safe to run every time (it only adds what is missing).
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DbSeeder));
        var context = provider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        await SeedRolesAsync(provider.GetRequiredService<RoleManager<IdentityRole>>());
        await SeedAdminAsync(
            provider.GetRequiredService<UserManager<ApplicationUser>>(),
            provider.GetRequiredService<IOptions<SeedAdminSettings>>().Value,
            logger);
        await SeedSettingsAsync(context);
        await SeedCategoriesAsync(context);
        await SeedAttributesAsync(context);
        await StarterContentSeeder.SeedAsync(context, logger);

        // Sample products for trying the store (Development only, see appsettings.Development.json).
        if (provider.GetRequiredService<IConfiguration>().GetValue<bool>("Seed:SampleCatalog"))
        {
            await SampleCatalogSeeder.SeedAsync(context, logger);
            await SampleDiscountSeeder.SeedAsync(context, logger);
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role)) await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, SeedAdminSettings settings, ILogger logger)
    {
        if (await userManager.FindByEmailAsync(settings.Email) is not null) return;

        if (string.IsNullOrWhiteSpace(settings.Password))
        {
            logger.LogWarning("No admin account yet. Set one with: dotnet user-secrets set \"SeedAdmin:Password\" \"<password>\"");
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = settings.Email,
            Email = settings.Email,
            EmailConfirmed = true,
            FullName = settings.FullName
        };
        var result = await userManager.CreateAsync(admin, settings.Password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, AppRoles.Admin);
            logger.LogInformation("Admin account {Email} created", settings.Email);
        }
        else
        {
            logger.LogError("Could not create the admin account: {Errors}", string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }

    private static async Task SeedSettingsAsync(ApplicationDbContext context)
    {
        var defaults = new (string Key, string Value, string Group, string Description)[]
        {
            (StoreSettingKeys.StoreName, "Bin Rahat", "Store", "Store name"),
            (StoreSettingKeys.AnnouncementText, "Cash on delivery available across Pakistan", "Store", "Announcement bar text (empty hides the bar)"),
            (StoreSettingKeys.FooterTagline, "Considered clothing, watches and leather goods, made to be worn for years.", "Store", "Short brand line in the footer"),
            (StoreSettingKeys.ContactPhone, "", "Contact", "Phone shown in the footer"),
            (StoreSettingKeys.ContactEmail, "", "Contact", "Email shown in the footer"),
            (StoreSettingKeys.ContactWhatsApp, "", "Contact", "WhatsApp number (03XX XXXXXXX)"),
            (StoreSettingKeys.ContactCity, "", "Contact", "City shown in the footer"),
            (StoreSettingKeys.SocialInstagram, "", "Social", "Instagram page URL"),
            (StoreSettingKeys.SocialFacebook, "", "Social", "Facebook page URL"),
            (StoreSettingKeys.SocialTikTok, "", "Social", "TikTok page URL"),
            (StoreSettingKeys.ShippingFlatFee, "250", "Shipping", "Flat shipping fee in PKR"),
            (StoreSettingKeys.ShippingFreeAbove, "5000", "Shipping", "Free shipping when the order is at least this much (PKR); empty = never free")
        };

        var existingKeys = await context.StoreSettings.Select(s => s.Key).ToListAsync();
        var missing = defaults.Where(d => !existingKeys.Contains(d.Key))
            .Select(d => new StoreSetting { Key = d.Key, Value = d.Value, Group = d.Group, Description = d.Description })
            .ToList();

        if (missing.Count == 0) return;
        context.StoreSettings.AddRange(missing);
        await context.SaveChangesAsync();
    }

    /// <summary>Starting option presets for the product editor (edit them under Catalog → Attributes).</summary>
    private static async Task SeedAttributesAsync(ApplicationDbContext context)
    {
        if (await context.CatalogAttributes.AnyAsync()) return;

        var presets = new (string Name, (string Value, string? Hex)[] Values)[]
        {
            ("Size", [("XS", null), ("S", null), ("M", null), ("L", null), ("XL", null), ("XXL", null)]),
            ("Colour", [("Black", "#1C1A18"), ("White", "#F7F4EF"), ("Navy", "#1F2A44"), ("Tan", "#B38F55"),
                        ("Brown", "#6B4A2F"), ("Olive", "#5C6142"), ("Grey", "#8A8178"), ("Maroon", "#6E1F2B")]),
            ("Shoe size", [("39", null), ("40", null), ("41", null), ("42", null), ("43", null), ("44", null), ("45", null)])
        };

        var sort = 0;
        foreach (var (name, values) in presets)
        {
            var attribute = new CatalogAttribute { Name = name, SortOrder = sort++ };
            for (var i = 0; i < values.Length; i++)
                attribute.Values.Add(new CatalogAttributeValue { Value = values[i].Value, ColorHex = values[i].Hex, SortOrder = i });
            context.CatalogAttributes.Add(attribute);
        }
        await context.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        // The Phase 1 menu; rename or add categories from the admin later.
        var tree = new (string Name, string[] Children)[]
        {
            ("Men", ["Shirts and tops", "Trousers", "Outerwear", "Footwear"]),
            ("Women", ["Dresses", "Kurtas", "Shawls", "Footwear"]),
            ("Watches", ["Automatic", "Chronograph", "Dress watches", "Straps"]),
            ("Accessories", ["Leather goods", "Belts", "Fragrance", "Gift sets"])
        };

        var sort = 0;
        foreach (var (name, children) in tree)
        {
            var parentSlug = SlugHelper.Generate(name);
            var parent = new Category { Name = name, Slug = parentSlug, SortOrder = sort++ };
            var childSort = 0;
            foreach (var child in children)
            {
                parent.SubCategories.Add(new Category
                {
                    Name = child,
                    Slug = $"{parentSlug}-{SlugHelper.Generate(child)}",
                    SortOrder = childSort++
                });
            }
            context.Categories.Add(parent);
        }

        await context.SaveChangesAsync();
    }
}
