using BinRahat.Web.Models.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinRahat.Web.Data.Configurations.Sales;

public class OrderStatusHistoryConfiguration : BaseEntityConfiguration<OrderStatusHistory>
{
    protected override void ConfigureEntity(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.Property(h => h.Note).HasMaxLength(1000);
        builder.HasOne(h => h.Order).WithMany(o => o.StatusHistory).HasForeignKey(h => h.OrderId);
    }
}
