using BinRahat.Web.Models.Entities.Content;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="BlogPost"/>. Add BlogPost-specific LINQ queries here.</summary>
public interface IBlogPostRepository : IGenericRepository<BlogPost>
{
}
