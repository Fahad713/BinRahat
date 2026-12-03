using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Models.Enums;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Data;

/// <summary>
/// The store database. Table setup lives in <c>Data/Configurations</c> (one file per table).
/// Audit columns and soft delete are handled by <see cref="Interceptors.AuditSaveChangesInterceptor"/>.
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // Catalog
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductOption> ProductOptions => Set<ProductOption>();
    public DbSet<ProductOptionValue> ProductOptionValues => Set<ProductOptionValue>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductVariantOptionValue> ProductVariantOptionValues => Set<ProductVariantOptionValue>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<CatalogAttribute> CatalogAttributes => Set<CatalogAttribute>();
    public DbSet<CatalogAttributeValue> CatalogAttributeValues => Set<CatalogAttributeValue>();

    // Customers
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();

    // Sales
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<DiscountCode> DiscountCodes => Set<DiscountCode>();

    // Content
    public DbSet<HeroSlide> HeroSlides => Set<HeroSlide>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<BlogCategory> BlogCategories => Set<BlogCategory>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<ContentPage> ContentPages => Set<ContentPage>();
    public DbSet<FaqItem> FaqItems => Set<FaqItem>();

    // Settings
    public DbSet<StoreSetting> StoreSettings => Set<StoreSetting>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Nothing is ever hard-deleted, so no cascading deletes anywhere.
        foreach (var foreignKey in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            if (!foreignKey.IsOwnership && foreignKey.DeclaringEntityType.ClrType.Namespace?.StartsWith("BinRahat") == true)
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // All money is PKR with 2 decimals.
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);

        // Store enums as readable text.
        configurationBuilder.Properties<OrderStatus>().HaveConversion<string>().HaveMaxLength(32);
        configurationBuilder.Properties<PaymentStatus>().HaveConversion<string>().HaveMaxLength(32);
        configurationBuilder.Properties<PaymentMethod>().HaveConversion<string>().HaveMaxLength(32);
        configurationBuilder.Properties<DiscountType>().HaveConversion<string>().HaveMaxLength(32);
        configurationBuilder.Properties<OtpPurpose>().HaveConversion<string>().HaveMaxLength(32);
        configurationBuilder.Properties<NotificationChannel>().HaveConversion<string>().HaveMaxLength(16);
        configurationBuilder.Properties<NotificationStatus>().HaveConversion<string>().HaveMaxLength(16);
        configurationBuilder.Properties<ContentPageType>().HaveConversion<string>().HaveMaxLength(32);
    }
}
