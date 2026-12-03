using BinRahat.Web.Data;
using BinRahat.Web.Data.Interceptors;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Repositories;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Account;
using BinRahat.Web.Services.Admin.Catalog;
using BinRahat.Web.Services.Admin.Content;
using BinRahat.Web.Services.Admin.Dashboard;
using BinRahat.Web.Services.Admin.Marketing;
using BinRahat.Web.Services.Admin.People;
using BinRahat.Web.Services.Media;
using BinRahat.Web.Services.Catalog;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Content;
using BinRahat.Web.Services.Customers;
using BinRahat.Web.Services.Interfaces;
using BinRahat.Web.Services.Layout;
using BinRahat.Web.Services.Notifications;
using BinRahat.Web.Services.Payments;
using BinRahat.Web.Services.Sales;
using BinRahat.Web.Services.Seo;
using BinRahat.Web.Services.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Extensions;

/// <summary>All dependency-injection registrations, grouped by layer.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuditSaveChangesInterceptor>();
        services.AddDbContext<ApplicationDbContext>((provider, options) =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql => sql.EnableRetryOnFailure(3));
            options.AddInterceptors(provider.GetRequiredService<AuditSaveChangesInterceptor>());
        });
        return services;
    }

    public static IServiceCollection AddStoreIdentity(this IServiceCollection services)
    {
        services
            .AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedAccount = false;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddClaimsPrincipalFactory<AppUserClaimsPrincipalFactory>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/account/login";
            options.LogoutPath = "/account/logout";
            options.AccessDeniedPath = "/account/access-denied";
            options.Cookie.Name = "binrahat.auth";
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromDays(14);
        });

        // Deactivating an account or changing a role takes effect within 5 minutes on every device.
        services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(5));
        return services;
    }

    /// <summary>
    /// Registers the generic repository plus every I{Entity}Repository → {Entity}Repository pair
    /// found in the Repositories folder, so new repositories need no extra wiring.
    /// </summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        var implementations = typeof(GenericRepository<>).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericType: false }
                        && t.Namespace == typeof(GenericRepository<>).Namespace
                        && t.Name.EndsWith("Repository"));

        foreach (var implementation in implementations)
        {
            var contract = implementation.GetInterfaces().FirstOrDefault(i => i.Name == "I" + implementation.Name);
            if (contract is not null) services.AddScoped(contract, implementation);
        }
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.Configure<SmsSettings>(configuration.GetSection(SmsSettings.SectionName));
        services.Configure<PaymentSettings>(configuration.GetSection(PaymentSettings.SectionName));
        services.Configure<SeedAdminSettings>(configuration.GetSection(SeedAdminSettings.SectionName));
        services.Configure<CheckoutSettings>(configuration.GetSection(CheckoutSettings.SectionName));
        services.Configure<SiteSettings>(configuration.GetSection(SiteSettings.SectionName));

        services.AddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Business services
        services.AddScoped<IStoreSettingService, StoreSettingService>();
        services.AddScoped<IIntegrationSettingsService, IntegrationSettingsService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ILayoutService, LayoutService>();
        services.AddScoped<INewsletterService, NewsletterService>();
        services.AddScoped<IAccountService, AccountService>();

        // Storefront (phase 3)
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<IHomeContentService, HomeContentService>();

        // Content and SEO (phase 6)
        services.AddScoped<ISiteUrlService, SiteUrlService>();
        services.AddScoped<IStorefrontContentService, StorefrontContentService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<ISitemapService, SitemapService>();

        // Email + SMS
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<ISmsSender, LogOnlySmsSender>();
        services.AddHttpClient<HttpGatewaySmsSender>(c => c.Timeout = TimeSpan.FromSeconds(15));
        services.AddScoped<ISmsSender>(sp => sp.GetRequiredService<HttpGatewaySmsSender>());
        services.AddScoped<INotificationService, NotificationService>();

        // Payments: one IPaymentGateway per method. Add Meezan / UBL here later.
        services.AddHttpClient(nameof(EasypaisaGateway), c => c.Timeout = TimeSpan.FromSeconds(20));
        services.AddScoped<IPaymentGateway, CashOnDeliveryGateway>();
        services.AddScoped<IPaymentGateway, JazzCashGateway>();
        services.AddScoped<IPaymentGateway, EasypaisaGateway>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IPaymentSimulatorService, PaymentSimulatorService>();

        // Cart, checkout and orders (phase 4)
        services.AddScoped<ICartTokenStore, CartTokenStore>();
        services.AddScoped<IOrderAccessService, OrderAccessService>();
        services.AddScoped<IPricingService, PricingService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IOrderNotificationService, OrderNotificationService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddHostedService<UnconfirmedOrderCleanupService>();

        return services;
    }

    /// <summary>Admin (phase 5): one service per table, image uploads and the store dashboard.</summary>
    public static IServiceCollection AddAdminServices(this IServiceCollection services)
    {
        services.AddScoped<IMediaService, LocalMediaService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();

        // Catalog
        services.AddScoped<IBrandAdminService, BrandAdminService>();
        services.AddScoped<ICatalogAttributeAdminService, CatalogAttributeAdminService>();
        services.AddScoped<IProductAdminService, ProductAdminService>();

        // Content
        services.AddScoped<IHeroSlideAdminService, HeroSlideAdminService>();
        services.AddScoped<ITestimonialAdminService, TestimonialAdminService>();
        services.AddScoped<IBlogCategoryAdminService, BlogCategoryAdminService>();
        services.AddScoped<IBlogPostAdminService, BlogPostAdminService>();
        services.AddScoped<IContentPageAdminService, ContentPageAdminService>();
        services.AddScoped<IFaqItemAdminService, FaqItemAdminService>();

        // Marketing
        services.AddScoped<IDiscountCodeAdminService, DiscountCodeAdminService>();
        services.AddScoped<IReviewAdminService, ReviewAdminService>();

        // People
        services.AddScoped<ICustomerAdminService, CustomerAdminService>();
        services.AddScoped<IStaffService, StaffService>();

        return services;
    }
}
