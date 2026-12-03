using AutoMapper;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Customer;
using BinRahat.Web.Models.DTOs.Staff;
using BinRahat.Web.Models.ViewModels.Account;
using BinRahat.Web.Models.ViewModels.Admin.Common;
using BinRahat.Web.Models.ViewModels.Admin.People;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Customer accounts: list, one customer (orders, addresses), deactivate / restore.</summary>
[Route("admin/customers")]
public class CustomersController(ICustomerAdminService customers, IMapper mapper) : AdminControllerBase
{
    private const string BaseUrl = "/admin/customers";

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ListQueryViewModel query, CancellationToken ct)
    {
        var page = await customers.GetPageAsync(mapper.Map<ListQueryDto>(query), ct);
        var model = mapper.Map<AdminListViewModel<CustomerRowViewModel>>(page);
        model.Chrome = AdminListChromeBuilder.Build(BaseUrl, "Customers", "Customer", query, page.TotalPages,
            "Name, email or phone", "People with an account. Guests who checked out without one are on their orders only.", canCreate: false);
        return View(model);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Details(string id, CancellationToken ct)
    {
        var customer = await customers.GetAsync(id, ct);
        return customer is null ? NotFound() : View(mapper.Map<CustomerDetailViewModel>(customer));
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(string id, CancellationToken ct)
    {
        var result = await customers.SetActiveAsync(id, false, ct);
        Toast(result.Succeeded ? "Account deactivated. They can no longer sign in; their orders are kept." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}");
    }

    [HttpPost("{id}/restore")]
    public async Task<IActionResult> Restore(string id, CancellationToken ct)
    {
        var result = await customers.SetActiveAsync(id, true, ct);
        Toast(result.Succeeded ? "Account restored. They can sign in again." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}");
    }
}

/// <summary>Staff accounts and roles. Admins only.</summary>
[Authorize(Roles = AppRoles.Admin)]
[Route("admin/staff")]
public class StaffController(IStaffService staff, IMapper mapper) : AdminControllerBase
{
    private const string BaseUrl = "/admin/staff";

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ListQueryViewModel query, CancellationToken ct)
    {
        var page = await staff.GetPageAsync(mapper.Map<ListQueryDto>(query), ct);
        var list = mapper.Map<AdminListViewModel<StaffRowViewModel>>(page);
        list.Chrome = AdminListChromeBuilder.Build(BaseUrl, "Staff and roles", "Staff member", query, page.TotalPages,
            "Name or email", "Everyone who can open this admin, and what each role is allowed to do.", canCreate: true);

        var counts = await staff.GetRoleCountsAsync(ct);
        var roles = AppRoles.StaffRoles
            .Select(role => new RoleCardViewModel { Name = role, Description = AppRoles.Describe(role), ActiveCount = counts.GetValueOrDefault(role) })
            .ToList();

        return View(new StaffListViewModel { List = list, Roles = roles });
    }

    [HttpGet("new")]
    public IActionResult Create() => View(AdminViews.CrudForm, CreatePage(new StaffCreateViewModel()));

    [HttpPost("new")]
    public async Task<IActionResult> Create([FromForm] StaffCreateViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await staff.CreateAsync(mapper.Map<CreateStaffDto>(form), ct);
            if (result.Succeeded)
            {
                Toast($"{form.FullName} can now sign in as {form.Role}.");
                return Redirect($"{BaseUrl}/{result.Data}");
            }
            AddErrors(result);
        }
        return View(AdminViews.CrudForm, CreatePage(form));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Details(string id, CancellationToken ct)
    {
        var member = await staff.GetAsync(id, ct);
        return member is null ? NotFound() : View(DetailPage(member, new StaffPasswordViewModel()));
    }

    [HttpPost("{id}/role")]
    public async Task<IActionResult> Role(string id, [FromForm] string role, CancellationToken ct)
    {
        var result = await staff.ChangeRoleAsync(id, role, ct);
        Toast(result.Succeeded ? $"Role changed to {role}." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}");
    }

    [HttpPost("{id}/password")]
    public async Task<IActionResult> Password(string id, [Bind(Prefix = "Password")] StaffPasswordViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await staff.SetPasswordAsync(id, form.NewPassword, ct);
            if (result.Succeeded)
            {
                Toast("New password set. Share it with them privately.");
                return Redirect($"{BaseUrl}/{id}");
            }
            AddErrors(result);
        }

        var member = await staff.GetAsync(id, ct);
        return member is null ? NotFound() : View(nameof(Details), DetailPage(member, form));
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(string id, CancellationToken ct)
    {
        var result = await staff.SetActiveAsync(id, false, ct);
        Toast(result.Succeeded ? "Staff account deactivated. They can no longer sign in." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}");
    }

    [HttpPost("{id}/restore")]
    public async Task<IActionResult> Restore(string id, CancellationToken ct)
    {
        var result = await staff.SetActiveAsync(id, true, ct);
        Toast(result.Succeeded ? "Staff account restored." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}");
    }

    private AdminFormPageViewModel CreatePage(StaffCreateViewModel form)
    {
        ViewData[nameof(StaffCreateViewModel.Role) + "Options"] = AppRoles.StaffRoles
            .Select(r => new SelectListItem($"{r}: {AppRoles.Describe(r)}", r, r == form.Role)).ToList();
        return new AdminFormPageViewModel
        {
            Title = "Add staff member",
            Singular = "Staff member",
            Intro = "They sign in on the normal sign-in page with this email and password, and land in the admin.",
            BackUrl = BaseUrl,
            ActionUrl = $"{BaseUrl}/new",
            Form = form
        };
    }

    private StaffDetailViewModel DetailPage(StaffMemberDto member, StaffPasswordViewModel password) => new()
    {
        Member = mapper.Map<StaffRowViewModel>(member),
        RoleOptions = AppRoles.StaffRoles.Select(r => new SelectListItem(r, r, r == member.Role)).ToList(),
        Password = password
    };
}

/// <summary>Any staff member: change their own password.</summary>
[Route("admin/my-password")]
public class MyPasswordController(IAccountService account, IMapper mapper) : AdminControllerBase
{
    [HttpGet("")]
    public IActionResult Index() => View(new ChangePasswordViewModel());

    [HttpPost("")]
    public async Task<IActionResult> Index(ChangePasswordViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await account.ChangePasswordAsync(mapper.Map<ChangePasswordDto>(form), ct);
            if (result.Succeeded)
            {
                Toast("Your password is changed.");
                return Redirect("/admin");
            }
            AddErrors(result);
        }
        return View(form);
    }
}

/// <summary>Builds the title, chips, search and pager of an admin list that is not a CrudControllerBase table.</summary>
public static class AdminListChromeBuilder
{
    public static AdminListChrome Build(string baseUrl, string title, string singular, ListQueryViewModel query, int totalPages,
        string searchPlaceholder, string? intro, bool canCreate)
    {
        string Url(string? q, ListStatusFilter status, int page)
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(q)) parts.Add("q=" + Uri.EscapeDataString(q));
            if (status != ListStatusFilter.Active) parts.Add("status=" + status);
            if (page > 1) parts.Add("page=" + page);
            return parts.Count == 0 ? baseUrl : baseUrl + "?" + string.Join("&", parts);
        }

        return new AdminListChrome
        {
            Title = title,
            Singular = singular,
            Intro = intro,
            BaseUrl = baseUrl,
            CreateUrl = canCreate ? $"{baseUrl}/new" : null,
            Search = query.Q,
            SearchPlaceholder = searchPlaceholder,
            Status = query.Status,
            Filters =
            [
                new() { Label = "Active", Url = Url(query.Q, ListStatusFilter.Active, 1), IsOn = query.Status == ListStatusFilter.Active },
                new() { Label = "Deactivated", Url = Url(query.Q, ListStatusFilter.Inactive, 1), IsOn = query.Status == ListStatusFilter.Inactive },
                new() { Label = "All", Url = Url(query.Q, ListStatusFilter.All, 1), IsOn = query.Status == ListStatusFilter.All }
            ],
            Pager = PagerViewModel.Create(Math.Max(1, query.Page), totalPages, p => Url(query.Q, query.Status, p))
        };
    }
}
