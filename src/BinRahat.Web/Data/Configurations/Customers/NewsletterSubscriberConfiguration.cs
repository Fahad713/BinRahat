using BinRahat.Web.Models.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Customers;

public class NewsletterSubscriberConfiguration : BaseEntityConfiguration<NewsletterSubscriber>
{
    protected override void ConfigureEntity(EntityTypeBuilder<NewsletterSubscriber> builder)
    {
        builder.Property(n => n.Email).HasMaxLength(256).IsRequired();
        builder.Property(n => n.Source).HasMaxLength(60);
        builder.HasIndex(n => n.Email).IsUnique();
    }
}
