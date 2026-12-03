using AutoMapper;
using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.ViewModels.Admin.Catalog;
using BinRahat.Web.Models.ViewModels.Admin.Common;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Categories as a two-level tree (e.g. Men → Shirts). Uses the shared add/edit page.</summary>
[Authorize(Roles = AppRoles.Editors)]
[Route("admin/categories")]
public class CategoriesController(ICategoryService categories, IMapper mapper) : AdminControllerBase
{
    private const string BaseUrl = "/admin/categories";

    [HttpGet("")]
    public async Task<IActionResult> Index(bool inactive, CancellationToken ct)
    {
        var tree = await categories.GetAdminTreeAsync(ct);
        var model = new CategoryListViewModel
        {
            Rows = mapper.Map<List<CategoryRowViewModel>>(tree.Where(t => inactive || t.Category.IsActive)),
            ShowInactive = inactive
        };
        return View(model);
    }

    [HttpGet("new")]
    public async Task<IActionResult> Create(int? parent, CancellationToken ct)
    {
        var form = new CategoryFormViewModel { ParentCategoryId = parent };
        return await FormAsync(form, null, ct);
    }

    [HttpPost("new")]
    public async Task<IActionResult> Create([FromForm] CategoryFormViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await categories.CreateAsync(mapper.Map<CreateCategoryDto>(form), ct);
            if (result.Succeeded)
            {
                Toast("Category added.");
                return Redirect($"{BaseUrl}/{result.Data!.Id}");
            }
            AddErrors(result);
        }
        return await FormAsync(form, null, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct);
        return category is null ? NotFound() : await FormAsync(mapper.Map<CategoryFormViewModel>(category), category, ct);
    }

    [HttpPost("{id:int}")]
    public async Task<IActionResult> Edit(int id, [FromForm] CategoryFormViewModel form, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct);
        if (category is null) return NotFound();

        if (ModelState.IsValid)
        {
            var dto = mapper.Map<UpdateCategoryDto>(form, o => o.AfterMap((_, d) => d.Id = id));
            var result = await categories.UpdateAsync(dto, ct);
            if (result.Succeeded)
            {
                Toast("Category saved.");
                return Redirect($"{BaseUrl}/{id}");
            }
            AddErrors(result);
        }
        return await FormAsync(form, category, ct);
    }

    [HttpPost("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        var result = await categories.DeleteAsync(id, ct);
        Toast(result.Succeeded ? "Category deactivated. It no longer shows in the store." : result.Errors.First());
        return Redirect(result.Succeeded ? BaseUrl : $"{BaseUrl}/{id}");
    }

    [HttpPost("{id:int}/restore")]
    public async Task<IActionResult> Restore(int id, CancellationToken ct)
    {
        var result = await categories.RestoreAsync(id, ct);
        Toast(result.Succeeded ? "Category restored." : result.Errors.First());
        return Redirect($"{BaseUrl}/{id}");
    }

    private async Task<IActionResult> FormAsync(CategoryFormViewModel form, CategoryDto? category, CancellationToken ct)
    {
        var parents = (await categories.GetAllAsync(includeInactive: false, ct))
            .Where(c => c.ParentCategoryId is null && c.Id != category?.Id);
        ViewData[nameof(CategoryFormViewModel.ParentCategoryId) + "Options"] =
            parents.Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == form.ParentCategoryId)).ToList();

        return View(AdminViews.CrudForm, new AdminFormPageViewModel
        {
            Title = category is null ? "Add category" : "Edit category",
            Singular = "Category",
            BackUrl = BaseUrl,
            ActionUrl = category is null ? $"{BaseUrl}/new" : $"{BaseUrl}/{category.Id}",
            Id = category?.Id,
            IsActive = category?.IsActive ?? true,
            AuditText = category is null ? null : DateDisplay.Audit(category.CreatedAt, category.CreatedBy, category.UpdatedAt, category.UpdatedBy),
            ViewUrl = category is null ? null : $"/shop/{category.Slug}",
            Form = form,
            UploadFolder = "categories"
        });
    }
}
