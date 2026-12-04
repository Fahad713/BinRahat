using System.Text;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.ViewModels.Admin.Common;
using BinRahat.Web.Models.ViewModels.Admin.Marketing;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Review moderation: new reviews wait here until approved. Every staff role can moderate.</summary>
[Route("admin/reviews")]
public class ReviewsController(IReviewAdminService reviews, IMapper mapper) : AdminControllerBase
{
    private const string BaseUrl = "/admin/reviews";

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ReviewListQueryViewModel query, CancellationToken ct)
    {
        var page = await reviews.GetPageAsync(mapper.Map<ReviewAdminQueryDto>(query), ct);
        var list = mapper.Map<AdminListViewModel<ReviewRowViewModel>>(page);
        string Url(ReviewAdminFilter filter, int p, string? q = null) =>
            BaseUrl + "?filter=" + filter + (string.IsNullOrWhiteSpace(q) ? "" : "&q=" + Uri.EscapeDataString(q)) + (p > 1 ? "&page=" + p : "");

        list.Chrome = new AdminListChrome
        {
            Title = "Reviews",
            Singular = "Review",
            Intro = "New reviews stay hidden until you approve them. Approving updates the product's stars.",
            BaseUrl = BaseUrl,
            Search = query.Q,
            SearchPlaceholder = "Product, name or words",
            Filters = new[] { ("Waiting", ReviewAdminFilter.Pending), ("Approved", ReviewAdminFilter.Approved), ("Removed", ReviewAdminFilter.Removed), ("All", ReviewAdminFilter.All) }
                .Select(f => new AdminFilterChipViewModel { Label = f.Item1, Url = Url(f.Item2, 1), IsOn = f.Item2 == query.Filter }).ToList(),
            Pager = PagerViewModel.Create(page.Page, page.TotalPages, p => Url(query.Filter, p, query.Q))
        };

        return View(new ReviewListViewModel
        {
            List = list,
            PendingCount = await reviews.CountPendingAsync(ct),
            Filter = query.Filter,
            ReturnUrl = Url(query.Filter, query.Page, query.Q)
        });
    }

    [HttpPost("{id:int}/approve")]
    public Task<IActionResult> Approve(int id, [FromForm] string? returnUrl, CancellationToken ct) =>
        ActAsync(reviews.ApproveAsync(id, ct), "Review approved. It now shows on the product page.", returnUrl);

    [HttpPost("{id:int}/hide")]
    public Task<IActionResult> Hide(int id, [FromForm] string? returnUrl, CancellationToken ct) =>
        ActAsync(reviews.HideAsync(id, ct), "Review hidden from the product page.", returnUrl);

    [HttpPost("{id:int}/remove")]
    public Task<IActionResult> Remove(int id, [FromForm] string? returnUrl, CancellationToken ct) =>
        ActAsync(reviews.RemoveAsync(id, ct), "Review removed. You can restore it from the Removed list.", returnUrl);

    [HttpPost("{id:int}/restore")]
    public Task<IActionResult> Restore(int id, [FromForm] string? returnUrl, CancellationToken ct) =>
        ActAsync(reviews.RestoreAsync(id, ct), "Review restored (still waiting for approval unless it was approved before).", returnUrl);

    private async Task<IActionResult> ActAsync(Task<ServiceResult> action, string message, string? returnUrl)
    {
        var result = await action;
        Toast(result.Succeeded ? message : string.Join(" ", result.Errors));
        return Redirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : BaseUrl);
    }
}

/// <summary>Newsletter subscribers: list, unsubscribe / resubscribe, and a CSV export for a mailing tool.</summary>
[Authorize(Roles = AppRoles.Editors)]
[Route("admin/subscribers")]
public class SubscribersController(INewsletterService newsletter, TimeProvider clock, IMapper mapper) : AdminControllerBase
{
    private const string BaseUrl = "/admin/subscribers";

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ListQueryViewModel query, CancellationToken ct)
    {
        var page = await newsletter.GetPageAsync(mapper.Map<ListQueryDto>(query), ct);
        var model = mapper.Map<AdminListViewModel<SubscriberRowViewModel>>(page);
        model.Chrome = AdminListChromeBuilder.Build(BaseUrl, "Newsletter subscribers", "Subscriber", query, page.TotalPages,
            "Search by email", "People who signed up for news and offers. Download the list to use it in a mailing tool.", canCreate: false);
        model.Chrome.Filters[0].Label = "Subscribed";
        model.Chrome.Filters[1].Label = "Unsubscribed";
        return View(model);
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        var csv = await newsletter.ExportCsvAsync(ct);
        var name = $"binrahat-subscribers-{DateDisplay.ToPakistan(clock.GetUtcNow().UtcDateTime):yyyy-MM-dd}.csv";
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray(), "text/csv", name);
    }

    [HttpPost("{id:int}/unsubscribe")]
    public async Task<IActionResult> Unsubscribe(int id, CancellationToken ct)
    {
        var result = await newsletter.UnsubscribeAsync(id, ct);
        Toast(result.Succeeded ? "Unsubscribed." : string.Join(" ", result.Errors));
        return Redirect(BaseUrl);
    }

    [HttpPost("{id:int}/resubscribe")]
    public async Task<IActionResult> Resubscribe(int id, CancellationToken ct)
    {
        var result = await newsletter.ResubscribeAsync(id, ct);
        Toast(result.Succeeded ? "Subscribed again." : string.Join(" ", result.Errors));
        return Redirect(BaseUrl + "?status=All");
    }
}
