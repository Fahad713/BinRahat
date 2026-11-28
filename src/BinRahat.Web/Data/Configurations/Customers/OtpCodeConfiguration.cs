using BinRahat.Web.Models.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Customers;

public class OtpCodeConfiguration : BaseEntityConfiguration<OtpCode>
{
    protected override void ConfigureEntity(EntityTypeBuilder<OtpCode> builder)
    {
        builder.Property(o => o.Phone).HasMaxLength(20).IsRequired();
        builder.Property(o => o.CodeHash).HasMaxLength(128).IsRequired();
        builder.Property(o => o.Reference).HasMaxLength(64);
        builder.HasIndex(o => new { o.Phone, o.Purpose, o.ExpiresAt });
    }
}
