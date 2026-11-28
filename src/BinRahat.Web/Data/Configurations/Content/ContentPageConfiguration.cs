using BinRahat.Web.Models.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Content;

public class ContentPageConfiguration : BaseEntityConfiguration<ContentPage>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ContentPage> builder)
    {
        builder.Property(p => p.Title).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(220).IsRequired();
        builder.Property(p => p.Content).IsRequired();
        builder.Property(p => p.MetaTitle).HasMaxLength(160);
        builder.Property(p => p.MetaDescription).HasMaxLength(320);
        builder.HasIndex(p => p.Slug).IsUnique();
    }
}
