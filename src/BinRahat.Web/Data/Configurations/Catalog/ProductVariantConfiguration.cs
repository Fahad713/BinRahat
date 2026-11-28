using BinRahat.Web.Models.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Catalog;

public class ProductVariantConfiguration : BaseEntityConfiguration<ProductVariant>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.Property(v => v.Sku).HasMaxLength(64).IsRequired();
        builder.Property(v => v.Title).HasMaxLength(200).IsRequired();
        builder.HasIndex(v => v.Sku).IsUnique();

        builder.HasOne(v => v.Product).WithMany(p => p.Variants).HasForeignKey(v => v.ProductId);
        builder.HasOne(v => v.Image).WithMany().HasForeignKey(v => v.ProductImageId);
    }
}
