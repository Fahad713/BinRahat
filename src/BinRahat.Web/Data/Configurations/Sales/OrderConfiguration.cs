using BinRahat.Web.Models.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Sales;

public class OrderConfiguration : BaseEntityConfiguration<Order>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.OrderNumber).HasMaxLength(20).IsRequired();
        builder.Property(o => o.CustomerName).HasMaxLength(150).IsRequired();
        builder.Property(o => o.Email).HasMaxLength(256);
        builder.Property(o => o.Phone).HasMaxLength(20).IsRequired();
        builder.Property(o => o.ShippingFullName).HasMaxLength(150).IsRequired();
        builder.Property(o => o.ShippingPhone).HasMaxLength(20).IsRequired();
        builder.Property(o => o.ShippingAddressLine1).HasMaxLength(250).IsRequired();
        builder.Property(o => o.ShippingAddressLine2).HasMaxLength(250);
        builder.Property(o => o.ShippingCity).HasMaxLength(80).IsRequired();
        builder.Property(o => o.ShippingProvince).HasMaxLength(80);
        builder.Property(o => o.ShippingPostalCode).HasMaxLength(12);
        builder.Property(o => o.DiscountCodeText).HasMaxLength(40);
        builder.Property(o => o.CustomerNote).HasMaxLength(1000);
        builder.Property(o => o.CourierName).HasMaxLength(80);
        builder.Property(o => o.TrackingNumber).HasMaxLength(80);

        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.HasIndex(o => o.Phone);
        builder.HasIndex(o => new { o.Status, o.PlacedAt });

        builder.HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId);
        builder.HasOne(o => o.DiscountCode).WithMany().HasForeignKey(o => o.DiscountCodeId);
    }
}
