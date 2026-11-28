using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Entities.Identity;

namespace BinRahat.Web.Models.Entities.Sales;

/// <summary>A shopping cart. Guests are identified by <see cref="CartToken"/> (stored in a cookie).</summary>
public class Cart : BaseEntity
{
    public Guid CartToken { get; set; } = Guid.NewGuid();
    public string? UserId { get; set; }
    public string? DiscountCodeText { get; set; }

    public ApplicationUser? User { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
