using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Entities.Identity;

namespace BinRahat.Web.Models.Entities.Customers;

public class WishlistItem : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int ProductId { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
