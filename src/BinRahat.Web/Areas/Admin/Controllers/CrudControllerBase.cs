using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.ViewModels.Admin.Common;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>
/// List, add, edit, deactivate and restore for a simple table. A table's controller inherits this,
/// sets its route, names and dropdowns, and has its own Index view (the table columns). The add/edit
/// page is shared: its fields come from the form view model's attributes (see EditorTemplates/Object).
/// No business rules here: everything goes through the table's service.
/// </summary>
public abstract class CrudControllerBase<TDto, TEditDto, TRowVm, TFormVm>(
    ICrudService<TDto, TEditDto> service,
    IMapper mapper) : AdminControllerBase
    where TDto : class, IAuditedDto
    where TFormVm : class, new()
{
    public const string FormView = AdminViews.CrudForm;

    protected IMapper Mapper { get; } = mapper;

    /// <summary>"Brands".</summary>
    protected abstract string Plural { get; }
    /// <summary>"Brand".</summary>
    protected abstract string Singular { get; }
    /// <summary>"/admin/brands".</summary>
    protected abstract string BaseUrl { get; }

    protected virtual string? ListIntro => null;
    protected virtual string? FormIntro => null;
    protected virtual string SearchPlaceholder => $"Search {Plural.ToLowerInvariant()}";
    protected virtual string UploadFolder => "content";

    /// <summary>Link to the row on the storefront, shown on the edit page.</summary>
    protected virtual string? StorefrontUrl(TDto dto) => null;

    /// <summary>Fill dropdowns (ViewData["{Property}Options"]) and defaults before the form is shown.</summary>
    protected virtual Task PrepareFormAsync(TFormVm form, int? id, CancellationToken ct) => Task.CompletedTask;

    // ---------- List ----------
    [HttpGet("")]
    public virtual async Task<IActionResult> Index([FromQuery] ListQueryViewModel query, CancellationToken ct)
    {
        var page = await service.GetPageAsync(Mapper.Map<ListQueryDto>(query), ct);
        var model = Mapper.Map<AdminListViewModel<TRowVm>>(page);
        model.Chrome = BuildChrome(query, page.TotalPages);
        return View(model);
    }

    // ---------- Add ----------
    [HttpGet("new")]
    public virtual async Task<IActionResult> Create(CancellationToken ct)
    {
        var form = new TFormVm();
        await PrepareFormAsync(form, null, ct);
        return View(FormView, FormPage(form, null));
    }

    [HttpPost("new")]
    public virtual async Task<IActionResult> Create([FromForm] TFormVm form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await service.CreateAsync(Mapper.Map<TEditDto>(form), ct);
            if (result.Succeeded)
            {
                Toast($"{Singular} added.");
                return Redirect($"{BaseUrl}/{result.Data}");
            }
            AddErrors(result);
        }

        await PrepareFormAsync(form, null, ct);
        return View(FormView, FormPage(form, null));
    }

    // ---------- Edit ----------
    [HttpGet("{id:int}")]
    public virtual async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var dto = await service.GetByIdAsync(id, ct);
        if (dto is null) return NotFound();

        var form = Mapper.Map<TFormVm>(dto);
        await PrepareFormAsync(form, id, ct);
        return View(FormView, FormPage(form, dto));
    }

    [HttpPost("{id:int}")]
    public virtual async Task<IActionResult> Edit(int id, [FromForm] TFormVm form, CancellationToken ct)
    {
        var dto = await service.GetByIdAsync(id, ct);
        if (dto is null) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await service.UpdateAsync(id, Mapper.Map<TEditDto>(form), ct);
            if (result.Succeeded)
            {
                Toast($"{Singular} saved.");
                return Redirect($"{BaseUrl}/{id}");
            }
            AddErrors(result);
        }

        await PrepareFormAsync(form, id, ct);
        return View(FormView, FormPage(form, dto));
    }

    // ---------- Deactivate / restore (soft delete) ----------
    [HttpPost("{id:int}/deactivate")]
    public virtual async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        var result = await service.SetActiveAsync(id, false, ct);
        Toast(result.Succeeded ? $"{Singular} deactivated. You can restore it from the Deactivated list." : result.Errors.FirstOrDefault() ?? "Please try again.");
        return Redirect(result.Succeeded ? BaseUrl : $"{BaseUrl}/{id}");
    }

    [HttpPost("{id:int}/restore")]
    public virtual async Task<IActionResult> Restore(int id, CancellationToken ct)
    {
        var result = await service.SetActiveAsync(id, true, ct);
        Toast(result.Succeeded ? $"{Singular} restored." : result.Errors.FirstOrDefault() ?? "Please try again.");
        return Redirect($"{BaseUrl}/{id}");
    }

    // ---------- Helpers ----------
    protected AdminFormPageViewModel FormPage(TFormVm form, TDto? dto) => new()
    {
        Title = dto is null ? $"Add {Singular.ToLowerInvariant()}" : $"Edit {Singular.ToLowerInvariant()}",
        Singular = Singular,
        Intro = FormIntro,
        BackUrl = BaseUrl,
        ActionUrl = dto is null ? $"{BaseUrl}/new" : $"{BaseUrl}/{dto.Id}",
        Id = dto?.Id,
        IsActive = dto?.IsActive ?? true,
        AuditText = dto is null ? null : DateDisplay.Audit(dto.CreatedAt, dto.CreatedBy, dto.UpdatedAt, dto.UpdatedBy),
        ViewUrl = dto is null ? null : StorefrontUrl(dto),
        Form = form,
        UploadFolder = UploadFolder
    };

    protected AdminListChrome BuildChrome(ListQueryViewModel query, int totalPages) => new()
    {
        Title = Plural,
        Singular = Singular,
        Intro = ListIntro,
        BaseUrl = BaseUrl,
        CreateUrl = $"{BaseUrl}/new",
        Search = query.Q,
        SearchPlaceholder = SearchPlaceholder,
        Status = query.Status,
        Filters =
        [
            Chip("Active", ListStatusFilter.Active, query.Status),
            Chip("Deactivated", ListStatusFilter.Inactive, query.Status),
            Chip("All", ListStatusFilter.All, query.Status)
        ],
        Pager = PagerViewModel.Create(Math.Max(1, query.Page), totalPages, p => ListUrl(query.Q, query.Status, p))
    };

    private AdminFilterChipViewModel Chip(string label, ListStatusFilter status, ListStatusFilter current) => new()
    {
        Label = label,
        Url = ListUrl(null, status, 1),
        IsOn = status == current
    };

    protected string ListUrl(string? search, ListStatusFilter status, int page)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) parts.Add("q=" + Uri.EscapeDataString(search));
        if (status != ListStatusFilter.Active) parts.Add("status=" + status);
        if (page > 1) parts.Add("page=" + page);
        return parts.Count == 0 ? BaseUrl : BaseUrl + "?" + string.Join("&", parts);
    }
}
