using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class OrderStatusHistoryRepository(ApplicationDbContext context) : GenericRepository<OrderStatusHistory>(context), IOrderStatusHistoryRepository
{
}
