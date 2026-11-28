using BinRahat.Web.Models.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Sales;

public class PaymentTransactionConfiguration : BaseEntityConfiguration<PaymentTransaction>
{
    protected override void ConfigureEntity(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.Property(p => p.TransactionReference).HasMaxLength(64).IsRequired();
        builder.Property(p => p.ProviderTransactionId).HasMaxLength(100);
        builder.Property(p => p.ProviderResponseCode).HasMaxLength(20);
        builder.Property(p => p.ProviderResponseMessage).HasMaxLength(500);
        builder.HasIndex(p => p.TransactionReference).IsUnique();
        builder.HasOne(p => p.Order).WithMany(o => o.Payments).HasForeignKey(p => p.OrderId);
    }
}
