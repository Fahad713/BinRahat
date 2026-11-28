using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class PaymentTransactionRepository(ApplicationDbContext context) : GenericRepository<PaymentTransaction>(context), IPaymentTransactionRepository
{
}
