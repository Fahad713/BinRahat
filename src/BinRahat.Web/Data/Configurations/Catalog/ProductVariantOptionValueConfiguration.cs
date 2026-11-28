using BinRahat.Web.Models.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Catalog;

public class ProductVariantOptionValueConfiguration : BaseEntityConfiguration<ProductVariantOptionValue>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ProductVariantOptionValue> builder)
    {
        builder.HasIndex(x => new { x.ProductVariantId, x.ProductOptionValueId }).IsUnique();
        builder.HasOne(x => x.ProductVariant).WithMany(v => v.OptionValues).HasForeignKey(x => x.ProductVariantId);
        builder.HasOne(x => x.ProductOptionValue).WithMany(v => v.VariantOptionValues).HasForeignKey(x => x.ProductOptionValueId);
    }
}
