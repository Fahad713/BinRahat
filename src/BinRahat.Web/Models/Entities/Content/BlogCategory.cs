using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Content;

public class BlogCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public ICollection<BlogPost> Posts { get; set; } = new List<BlogPost>();
}
