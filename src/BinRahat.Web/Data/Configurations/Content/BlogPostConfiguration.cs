using BinRahat.Web.Models.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Content;

public class BlogPostConfiguration : BaseEntityConfiguration<BlogPost>
{
    protected override void ConfigureEntity(EntityTypeBuilder<BlogPost> builder)
    {
        builder.Property(p => p.Title).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(220).IsRequired();
        builder.Property(p => p.Excerpt).HasMaxLength(500);
        builder.Property(p => p.Content).IsRequired();
        builder.Property(p => p.CoverImageUrl).HasMaxLength(500);
        builder.Property(p => p.AuthorName).HasMaxLength(120);
        builder.Property(p => p.MetaTitle).HasMaxLength(160);
        builder.Property(p => p.MetaDescription).HasMaxLength(320);
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => new { p.IsPublished, p.PublishedAt });
        builder.HasOne(p => p.BlogCategory).WithMany(c => c.Posts).HasForeignKey(p => p.BlogCategoryId);
    }
}
