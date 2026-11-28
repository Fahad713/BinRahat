using BinRahat.Web.Models.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Content;

public class HeroSlideConfiguration : BaseEntityConfiguration<HeroSlide>
{
    protected override void ConfigureEntity(EntityTypeBuilder<HeroSlide> builder)
    {
        builder.Property(s => s.Eyebrow).HasMaxLength(80);
        builder.Property(s => s.HeadingFilled).HasMaxLength(80).IsRequired();
        builder.Property(s => s.HeadingOutlined).HasMaxLength(80);
        builder.Property(s => s.Body).HasMaxLength(400);
        builder.Property(s => s.ImageUrl).HasMaxLength(500).IsRequired();
        builder.Property(s => s.MobileImageUrl).HasMaxLength(500);
        builder.Property(s => s.ImageAlt).HasMaxLength(200);
        builder.Property(s => s.ButtonText).HasMaxLength(40);
        builder.Property(s => s.ButtonUrl).HasMaxLength(300);
    }
}
