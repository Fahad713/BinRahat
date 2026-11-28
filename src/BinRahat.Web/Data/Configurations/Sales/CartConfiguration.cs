using BinRahat.Web.Models.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Sales;

public class CartConfiguration : BaseEntityConfiguration<Cart>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Cart> builder)
    {
        builder.Property(c => c.DiscountCodeText).HasMaxLength(40);
        builder.HasIndex(c => c.CartToken).IsUnique();
        builder.HasIndex(c => c.UserId);
        builder.HasOne(c => c.User).WithMany().HasForeignKey(c => c.UserId);
    }
}
