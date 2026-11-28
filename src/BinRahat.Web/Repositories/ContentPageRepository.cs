using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class ContentPageRepository(ApplicationDbContext context) : GenericRepository<ContentPage>(context), IContentPageRepository
{
}
