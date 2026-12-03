using BinRahat.Web.Models.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Catalog;

public class CatalogAttributeConfiguration : BaseEntityConfiguration<CatalogAttribute>
{
    protected override void ConfigureEntity(EntityTypeBuilder<CatalogAttribute> builder)
    {
        builder.Property(a => a.Name).HasMaxLength(60).IsRequired();
        builder.HasMany(a => a.Values).WithOne(v => v.CatalogAttribute).HasForeignKey(v => v.CatalogAttributeId);
    }
}

public class CatalogAttributeValueConfiguration : BaseEntityConfiguration<CatalogAttributeValue>
{
    protected override void ConfigureEntity(EntityTypeBuilder<CatalogAttributeValue> builder)
    {
        builder.Property(v => v.Value).HasMaxLength(60).IsRequired();
        builder.Property(v => v.ColorHex).HasMaxLength(9);
    }
}
