using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Content;

public class Testimonial : BaseEntity
{
    public string CustomerName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? PhotoUrl { get; set; }
    public int Rating { get; set; } = 5;
    public string Quote { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
