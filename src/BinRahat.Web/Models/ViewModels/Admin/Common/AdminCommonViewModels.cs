using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.ViewModels.Shop;

namespace BinRahat.Web.Models.ViewModels.Admin.Common;

/// <summary>Query string of every admin list: ?q=…&amp;status=Inactive&amp;page=2.</summary>
public class ListQueryViewModel
{
    public int Page { get; set; } = 1;
    public string? Q { get; set; }
    public ListStatusFilter Status { get; set; } = ListStatusFilter.Active;
}

/// <summary>A page of an admin list with its search box, status chips and pager.</summary>
public class AdminListViewModel<TRow>
{
    public List<TRow> Items { get; set; } = [];
    public int Page { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int FirstItem { get; set; }
    public int LastItem { get; set; }

    public AdminListChrome Chrome { get; set; } = new();
}

/// <summary>Everything around an admin list (title, links, filters) that is the same for every table.</summary>
public class AdminListChrome
{
    public string Title { get; set; } = string.Empty;
    public string Singular { get; set; } = string.Empty;
    public string? Intro { get; set; }
    public string BaseUrl { get; set; } = string.Empty;
    /// <summary>Null hides the "Add" button.</summary>
    public string? CreateUrl { get; set; }
    public string? Search { get; set; }
    public string SearchPlaceholder { get; set; } = "Search";
    public ListStatusFilter Status { get; set; }
    public List<AdminFilterChipViewModel> Filters { get; set; } = [];
    public PagerViewModel Pager { get; set; } = new();
}

/// <summary>A filter chip above a list.</summary>
public class AdminFilterChipViewModel
{
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsOn { get; set; }
}

/// <summary>The add / edit page around a form drawn from its view model's attributes.</summary>
public class AdminFormPageViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Singular { get; set; } = string.Empty;
    public string? Intro { get; set; }
    public string BackUrl { get; set; } = string.Empty;
    public string ActionUrl { get; set; } = string.Empty;
    public int? Id { get; set; }
    public bool IsNew => Id is null;
    public bool IsActive { get; set; } = true;
    /// <summary>"Added 3 Dec 2026 by admin@… · Last changed …".</summary>
    public string? AuditText { get; set; }
    /// <summary>Optional link to see the row on the storefront.</summary>
    public string? ViewUrl { get; set; }
    /// <summary>The form view model; its properties and attributes decide the fields.</summary>
    public object Form { get; set; } = new();
    /// <summary>Folder for image uploads on this form (e.g. "slides").</summary>
    public string UploadFolder { get; set; } = "content";
}
