using BinRahat.Web.Models.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Content;

public class BlogCategoryConfiguration : BaseEntityConfiguration<BlogCategory>
{
    protected override void ConfigureEntity(EntityTypeBuilder<BlogCategory> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(120).IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();
    }
}
