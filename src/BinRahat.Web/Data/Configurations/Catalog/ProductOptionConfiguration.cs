using BinRahat.Web.Models.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Catalog;

public class ProductOptionConfiguration : BaseEntityConfiguration<ProductOption>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ProductOption> builder)
    {
        builder.Property(o => o.Name).HasMaxLength(60).IsRequired();
        builder.HasOne(o => o.Product).WithMany(p => p.Options).HasForeignKey(o => o.ProductId);
    }
}
