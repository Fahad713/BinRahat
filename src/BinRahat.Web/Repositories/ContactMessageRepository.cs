using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class ContactMessageRepository(ApplicationDbContext context) : GenericRepository<ContactMessage>(context), IContactMessageRepository
{
}
