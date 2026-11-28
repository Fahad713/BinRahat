using BinRahat.Web.Models.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Customers;

public class ContactMessageConfiguration : BaseEntityConfiguration<ContactMessage>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(256).IsRequired();
        builder.Property(c => c.Phone).HasMaxLength(20);
        builder.Property(c => c.Subject).HasMaxLength(200);
        builder.Property(c => c.Message).HasMaxLength(4000).IsRequired();
    }
}
