using BinRahat.Web.Models.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Content;

public class FaqItemConfiguration : BaseEntityConfiguration<FaqItem>
{
    protected override void ConfigureEntity(EntityTypeBuilder<FaqItem> builder)
    {
        builder.Property(f => f.GroupName).HasMaxLength(80).IsRequired();
        builder.Property(f => f.Question).HasMaxLength(300).IsRequired();
        builder.Property(f => f.Answer).HasMaxLength(4000).IsRequired();
    }
}
