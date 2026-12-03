using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class BlogPostRepository(ApplicationDbContext context) : GenericRepository<BlogPost>(context), IBlogPostRepository
{
    /// <summary>The admin list shows each post's category.</summary>
    protected override IQueryable<BlogPost> ListQuery(bool includeInactive) =>
        Query(includeInactive).Include(p => p.BlogCategory);
}
