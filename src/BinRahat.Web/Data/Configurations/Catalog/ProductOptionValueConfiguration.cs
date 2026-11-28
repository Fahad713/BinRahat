using BinRahat.Web.Models.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Catalog;

public class ProductOptionValueConfiguration : BaseEntityConfiguration<ProductOptionValue>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ProductOptionValue> builder)
    {
        builder.Property(v => v.Value).HasMaxLength(80).IsRequired();
        builder.Property(v => v.ColorHex).HasMaxLength(9);
        builder.HasOne(v => v.ProductOption).WithMany(o => o.Values).HasForeignKey(v => v.ProductOptionId);
    }
}
