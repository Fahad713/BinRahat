using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Sales;

public class CartItem : BaseEntity
{
    public int CartId { get; set; }
    public int ProductVariantId { get; set; }
    public int Quantity { get; set; }

    public Cart Cart { get; set; } = null!;
    public ProductVariant ProductVariant { get; set; } = null!;
}
