using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class AddressRepository(ApplicationDbContext context) : GenericRepository<Address>(context), IAddressRepository
{
}
