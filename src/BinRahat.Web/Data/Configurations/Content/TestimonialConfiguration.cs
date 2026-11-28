using BinRahat.Web.Models.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Content;

public class TestimonialConfiguration : BaseEntityConfiguration<Testimonial>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Testimonial> builder)
    {
        builder.Property(t => t.CustomerName).HasMaxLength(120).IsRequired();
        builder.Property(t => t.Location).HasMaxLength(80);
        builder.Property(t => t.PhotoUrl).HasMaxLength(500);
        builder.Property(t => t.Quote).HasMaxLength(1000).IsRequired();
    }
}
