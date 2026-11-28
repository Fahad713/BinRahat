using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Content;

public class FaqItem : BaseEntity
{
    public string GroupName { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
