using BinRahat.Web.Models.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Catalog;

public class ReviewConfiguration : BaseEntityConfiguration<Review>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Review> builder)
    {
        builder.Property(r => r.ReviewerName).HasMaxLength(120).IsRequired();
        builder.Property(r => r.ReviewerEmail).HasMaxLength(256);
        builder.Property(r => r.Title).HasMaxLength(160);
        builder.Property(r => r.Body).HasMaxLength(4000).IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5"));

        builder.HasOne(r => r.Product).WithMany(p => p.Reviews).HasForeignKey(r => r.ProductId);
        builder.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId);
    }
}
