using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class ProductVariantRepository(ApplicationDbContext context) : GenericRepository<ProductVariant>(context), IProductVariantRepository
{
}
