using BinRahat.Web.Models.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Settings;

public class NotificationLogConfiguration : BaseEntityConfiguration<NotificationLog>
{
    protected override void ConfigureEntity(EntityTypeBuilder<NotificationLog> builder)
    {
        builder.Property(n => n.Recipient).HasMaxLength(256).IsRequired();
        builder.Property(n => n.Subject).HasMaxLength(300);
        builder.Property(n => n.Body).IsRequired();
        builder.Property(n => n.Provider).HasMaxLength(60);
        builder.Property(n => n.Error).HasMaxLength(1000);
        builder.HasIndex(n => new { n.Channel, n.CreatedAt });
    }
}
