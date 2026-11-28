using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Catalog;

public class Brand : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool ShowOnHome { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
