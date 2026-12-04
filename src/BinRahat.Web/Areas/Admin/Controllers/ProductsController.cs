using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Admin.Catalog;
using BinRahat.Web.Models.ViewModels.Admin.Common;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Products: the list, adding one, and the editor (details, photos, options and variants with stock).</summary>
[Authorize(Roles = AppRoles.Editors)]
[Route("admin/products")]
public class ProductsController(
    IProductAdminService products,
    ICategoryService categories,
    IBrandAdminService brands,
    ICatalogAttributeAdminService attributes,
    IMapper mapper) : AdminControllerBase
{
    private const string BaseUrl = "/admin/products";

    private static readonly (string Label, ProductAdminFilter Filter)[] FilterChips =
    [
        ("All", ProductAdminFilter.All), ("Published", ProductAdminFilter.Published), ("Drafts", ProductAdminFilter.Drafts),
        ("Low stock", ProductAdminFilter.LowStock), ("Sold out", ProductAdminFilter.SoldOut), ("Deactivated", ProductAdminFilter.Deactivated)
    ];

    // ---------- List ----------
    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ProductListQueryViewModel query, CancellationToken ct)
    {
        var page = await products.GetPageAsync(mapper.Map<ProductAdminQueryDto>(query), ct);
        var model = mapper.Map<ProductListViewModel>(page);
        model.Search = query.Q;
        model.CategoryId = query.Category;
        model.Filter = query.Filter;
        model.Filters = FilterChips.Select(f => new AdminFilterChipViewModel
        {
            Label = f.Label,
            Url = ListUrl(query.Q, query.Category, f.Filter, 1),
            IsOn = f.Filter == query.Filter
        }).ToList();
        model.CategoryOptions = await CategoryOptionsAsync(query.Category, ct);
        model.Pager = PagerViewModel.Create(page.Page, page.TotalPages, p => ListUrl(query.Q, query.Category, query.Filter, p));
        return View(model);
    }

    // ---------- Add ----------
    [HttpGet("new")]
    public async Task<IActionResult> Create(CancellationToken ct) => await CreateFormAsync(new ProductCreateViewModel(), ct);

    [HttpPost("new")]
    public async Task<IActionResult> Create([FromForm] ProductCreateViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await products.CreateAsync(mapper.Map<ProductEditDto>(form), ct);
            if (result.Succeeded)
            {
                Toast("Product added. Now add its photos, and sizes or colours if it has them.");
                return Redirect($"{BaseUrl}/{result.Data}");
            }
            AddErrors(result);
        }
        return await CreateFormAsync(form, ct);
    }

    // ---------- Editor ----------
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await EditorAsync(id, null, ct);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost("{id:int}")]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Form")] ProductFormViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await products.UpdateAsync(id, mapper.Map<ProductEditDto>(form), ct);
            if (result.Succeeded)
            {
                Toast("Product saved.");
                return Redirect($"{BaseUrl}/{id}");
            }
            AddErrors(result);
        }

        var model = await EditorAsync(id, form, ct);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost("{id:int}/options")]
    public async Task<IActionResult> Options(int id, [FromForm] string? optionsText, CancellationToken ct)
    {
        var result = await products.SaveOptionsAsync(id, optionsText, ct);
        Toast(result.Succeeded
            ? result.Data == 0 ? "Options saved." : $"Options saved. {result.Data} new variant{(result.Data == 1 ? "" : "s")} added with no stock yet: fill in their stock below."
            : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}#variants");
    }

    [HttpPost("{id:int}/variants")]
    public async Task<IActionResult> Variants(int id, [FromForm] List<VariantFormViewModel> variants, CancellationToken ct)
    {
        var result = await products.SaveVariantsAsync(id, mapper.Map<List<ProductVariantUpdateDto>>(variants), ct);
        Toast(result.Succeeded ? "Variants and stock saved." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}#variants");
    }

    // ---------- Photos ----------
    [HttpPost("{id:int}/images/upload")]
    [RequestSizeLimit(60 * 1024 * 1024)]
    public async Task<IActionResult> Upload(int id, [FromForm] List<IFormFile> files, CancellationToken ct)
    {
        var uploads = mapper.Map<List<UploadedFileDto>>(files);
        try
        {
            var result = await products.AddImagesAsync(id, uploads, ct);
            Toast(result.Succeeded
                ? $"{result.Data} photo{(result.Data == 1 ? "" : "s")} added." + (result.Errors.Count > 0 ? " " + string.Join(" ", result.Errors) : "")
                : string.Join(" ", result.Errors));
        }
        finally
        {
            foreach (var upload in uploads) await upload.Content.DisposeAsync();
        }
        return Redirect($"{BaseUrl}/{id}#photos");
    }

    [HttpPost("{id:int}/images")]
    public async Task<IActionResult> Images(int id, [FromForm] List<ImageFormViewModel> images, CancellationToken ct)
    {
        var result = await products.UpdateImagesAsync(id, mapper.Map<List<ProductImageUpdateDto>>(images), ct);
        Toast(result.Succeeded ? "Photo details saved." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}#photos");
    }

    [HttpPost("{id:int}/images/{imageId:int}/primary")]
    public async Task<IActionResult> PrimaryImage(int id, int imageId, CancellationToken ct)
    {
        var result = await products.SetPrimaryImageAsync(id, imageId, ct);
        Toast(result.Succeeded ? "Main photo changed." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}#photos");
    }

    [HttpPost("{id:int}/images/{imageId:int}/remove")]
    public async Task<IActionResult> RemoveImage(int id, int imageId, CancellationToken ct)
    {
        var result = await products.RemoveImageAsync(id, imageId, ct);
        Toast(result.Succeeded ? "Photo removed." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}#photos");
    }

    // ---------- Deactivate / restore ----------
    [HttpPost("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        var result = await products.SetActiveAsync(id, false, ct);
        Toast(result.Succeeded ? "Product deactivated. It no longer shows in the store; restore it any time." : string.Join(" ", result.Errors));
        return Redirect(result.Succeeded ? BaseUrl : $"{BaseUrl}/{id}");
    }

    [HttpPost("{id:int}/restore")]
    public async Task<IActionResult> Restore(int id, CancellationToken ct)
    {
        var result = await products.SetActiveAsync(id, true, ct);
        Toast(result.Succeeded ? "Product restored." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}");
    }

    // ---------- Helpers ----------
    private async Task<ProductEditorViewModel?> EditorAsync(int id, ProductFormViewModel? postedForm, CancellationToken ct)
    {
        var product = await products.GetAsync(id, ct);
        if (product is null) return null;

        var model = mapper.Map<ProductEditorViewModel>(product);
        if (postedForm is not null) model.Form = postedForm;

        model.Presets = (await attributes.GetActiveAsync(ct))
            .Select(a => new OptionPresetViewModel
            {
                Name = a.Name,
                Line = $"{a.Name}: " + string.Join(", ", a.Values.Select(v => v.ColorHex is null ? v.Value : $"{v.Value} {v.ColorHex}"))
            }).ToList();
        model.ImageOptions = model.Images.Select((img, i) => new SelectListItem(img.IsPrimary ? $"Photo {i + 1} (main)" : $"Photo {i + 1}", img.Id.ToString())).ToList();

        await FillFormOptionsAsync(model.Form.CategoryId, model.Form.BrandId, ct);
        return model;
    }

    private async Task<IActionResult> CreateFormAsync(ProductCreateViewModel form, CancellationToken ct)
    {
        await FillFormOptionsAsync(form.CategoryId, form.BrandId, ct);
        return View(AdminViews.CrudForm, new AdminFormPageViewModel
        {
            Title = "Add product",
            Singular = "Product",
            Intro = "Start with the basics. Photos, sizes and colours are added on the next page.",
            BackUrl = BaseUrl,
            ActionUrl = $"{BaseUrl}/new",
            Form = form,
            UploadFolder = "products"
        });
    }

    /// <summary>Category and brand dropdowns for the product form (read by EditorTemplates/Select).</summary>
    private async Task FillFormOptionsAsync(int? categoryId, int? brandId, CancellationToken ct)
    {
        ViewData[nameof(ProductFormViewModel.CategoryId) + "Options"] = await CategoryOptionsAsync(categoryId, ct);
        ViewData[nameof(ProductFormViewModel.BrandId) + "Options"] = (await brands.GetActiveAsync(ct))
            .Select(b => new SelectListItem(b.Name, b.Id.ToString(), b.Id == brandId)).ToList();
    }

    /// <summary>Categories as "Men", "Men › Shirts", …</summary>
    private async Task<List<SelectListItem>> CategoryOptionsAsync(int? selected, CancellationToken ct) =>
        (await categories.GetAdminTreeAsync(ct))
            .Where(c => c.Category.IsActive)
            .Select(c => new SelectListItem(c.ParentName is null ? c.Category.Name : $"{c.ParentName} › {c.Category.Name}", c.Category.Id.ToString(), c.Category.Id == selected))
            .ToList();

    private static string ListUrl(string? q, int? category, ProductAdminFilter filter, int page)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(q)) parts.Add("q=" + Uri.EscapeDataString(q));
        if (category is int c) parts.Add("category=" + c);
        if (filter != ProductAdminFilter.All) parts.Add("filter=" + filter);
        if (page > 1) parts.Add("page=" + page);
        return parts.Count == 0 ? BaseUrl : BaseUrl + "?" + string.Join("&", parts);
    }
}
