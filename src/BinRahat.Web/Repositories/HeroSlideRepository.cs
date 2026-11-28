using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class HeroSlideRepository(ApplicationDbContext context) : GenericRepository<HeroSlide>(context), IHeroSlideRepository
{
}
