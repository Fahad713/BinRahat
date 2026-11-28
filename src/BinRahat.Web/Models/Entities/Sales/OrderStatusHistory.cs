using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.Entities.Sales;

public class OrderStatusHistory : BaseEntity
{
    public int OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public string? Note { get; set; }
    public bool CustomerNotified { get; set; }

    public Order Order { get; set; } = null!;
}
