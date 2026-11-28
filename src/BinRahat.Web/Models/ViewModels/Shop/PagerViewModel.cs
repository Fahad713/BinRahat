namespace BinRahat.Web.Models.ViewModels.Shop;

/// <summary>Numbered pagination (shop and search). Rendered by Views/Shop/_Pager.cshtml.</summary>
public class PagerViewModel
{
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public string? PreviousUrl { get; set; }
    public string? NextUrl { get; set; }
    public List<PagerLinkViewModel> Links { get; set; } = [];
    /// <summary>Added to every link so the page opens at the results (e.g. "#results").</summary>
    public string Anchor { get; set; } = string.Empty;

    /// <summary>1 … 4 5 6 … 9: the first, the last and the pages around the current one.</summary>
    public static PagerViewModel Create(int page, int totalPages, Func<int, string> urlFor, string anchor = "")
    {
        var pager = new PagerViewModel { Page = page, TotalPages = totalPages, Anchor = anchor };
        if (totalPages <= 1) return pager;

        if (page > 1) pager.PreviousUrl = urlFor(page - 1);
        if (page < totalPages) pager.NextUrl = urlFor(page + 1);

        var shown = new SortedSet<int> { 1, totalPages };
        for (var n = page - 1; n <= page + 1; n++)
            if (n >= 1 && n <= totalPages) shown.Add(n);

        var previous = 0;
        foreach (var n in shown)
        {
            if (n - previous == 2) pager.Links.Add(new PagerLinkViewModel { Number = n - 1, Url = urlFor(n - 1) });
            else if (n - previous > 2) pager.Links.Add(new PagerLinkViewModel { IsGap = true });
            pager.Links.Add(new PagerLinkViewModel { Number = n, Url = urlFor(n), IsCurrent = n == page });
            previous = n;
        }
        return pager;
    }
}

public class PagerLinkViewModel
{
    public int Number { get; set; }
    public string Url { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
    /// <summary>An "…" between distant page numbers.</summary>
    public bool IsGap { get; set; }
}
