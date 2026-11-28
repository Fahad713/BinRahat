using BinRahat.Web.Models.Entities.Sales;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="PaymentTransaction"/>. Add PaymentTransaction-specific LINQ queries here.</summary>
public interface IPaymentTransactionRepository : IGenericRepository<PaymentTransaction>
{
}
