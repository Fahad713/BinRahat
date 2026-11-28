using BinRahat.Web.Models.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Sales;

public class DiscountCodeConfiguration : BaseEntityConfiguration<DiscountCode>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DiscountCode> builder)
    {
        builder.Property(d => d.Code).HasMaxLength(40).IsRequired();
        builder.Property(d => d.Description).HasMaxLength(250);
        builder.HasIndex(d => d.Code).IsUnique();
    }
}
