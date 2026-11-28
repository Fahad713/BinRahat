using BinRahat.Web.Models.Entities.Sales;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="OrderItem"/>. Add OrderItem-specific LINQ queries here.</summary>
public interface IOrderItemRepository : IGenericRepository<OrderItem>
{
}
