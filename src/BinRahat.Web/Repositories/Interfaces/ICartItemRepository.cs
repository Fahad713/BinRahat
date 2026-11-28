using BinRahat.Web.Models.Entities.Sales;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="CartItem"/>. Add CartItem-specific LINQ queries here.</summary>
public interface ICartItemRepository : IGenericRepository<CartItem>
{
}
