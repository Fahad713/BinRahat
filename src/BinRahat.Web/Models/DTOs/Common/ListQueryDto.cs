namespace BinRahat.Web.Models.DTOs.Common;

/// <summary>Which rows an admin list shows.</summary>
public enum ListStatusFilter
{
    /// <summary>Active rows only (the default).</summary>
    Active,
    /// <summary>Deactivated rows only.</summary>
    Inactive,
    All
}

/// <summary>Paging, search and status for the admin lists.</summary>
public class ListQueryDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public ListStatusFilter Status { get; set; } = ListStatusFilter.Active;
}
