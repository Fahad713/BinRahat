using BinRahat.Web.Models.Entities.Sales;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="Order"/>. Add Order-specific LINQ queries here.</summary>
public interface IOrderRepository : IGenericRepository<Order>
{
}
