using BinRahat.Web.Models.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Settings;

public class StoreSettingConfiguration : BaseEntityConfiguration<StoreSetting>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StoreSetting> builder)
    {
        builder.Property(s => s.Key).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Value).HasMaxLength(2000);
        builder.Property(s => s.Group).HasMaxLength(60).IsRequired();
        builder.Property(s => s.Description).HasMaxLength(300);
        builder.HasIndex(s => s.Key).IsUnique();
    }
}
