using BinRahat.Web.Models.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Customers;

public class WishlistItemConfiguration : BaseEntityConfiguration<WishlistItem>
{
    protected override void ConfigureEntity(EntityTypeBuilder<WishlistItem> builder)
    {
        builder.HasIndex(w => new { w.UserId, w.ProductId });
        builder.HasOne(w => w.User).WithMany().HasForeignKey(w => w.UserId);
        builder.HasOne(w => w.Product).WithMany().HasForeignKey(w => w.ProductId);
    }
}
