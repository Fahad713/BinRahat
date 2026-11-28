using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class ProductVariantOptionValueRepository(ApplicationDbContext context) : GenericRepository<ProductVariantOptionValue>(context), IProductVariantOptionValueRepository
{
}
