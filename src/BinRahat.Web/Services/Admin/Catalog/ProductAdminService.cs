using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Catalog;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Admin.Catalog;

/// <inheritdoc cref="IProductAdminService"/>
public class ProductAdminService(
    IProductRepository products,
    ICategoryRepository categories,
    IBrandRepository brands,
    IMediaService media,
    IMapper mapper,
    ILogger<ProductAdminService> logger) : IProductAdminService
{
    public const int MaxImages = 12;
    public const int MaxVariants = 100;

    // ---------- Reads ----------
    public async Task<PagedResultDto<ProductAdminRowDto>> GetPageAsync(ProductAdminQueryDto query, CancellationToken ct = default)
    {
        var (items, total) = await products.GetAdminPageAsync(query, ct);
        return new PagedResultDto<ProductAdminRowDto>
        {
            Items = mapper.Map<List<ProductAdminRowDto>>(items),
            Page = Math.Max(1, query.Page),
            PageSize = query.PageSize,
            TotalCount = total
        };
    }

    public async Task<ProductAdminDetailDto?> GetAsync(int id, CancellationToken ct = default)
    {
        var product = await products.GetForAdminAsync(id, ct);
        return product is null ? null : mapper.Map<ProductAdminDetailDto>(product);
    }

    // ---------- The product ----------
    public async Task<ServiceResult<int>> CreateAsync(ProductEditDto dto, CancellationToken ct = default)
    {
        Normalise(dto);
        var errors = await ValidateAsync(dto, null, ct);
        if (dto.InitialStock < 0) errors.Add("Stock can't be negative.");
        if (errors.Count > 0) return ServiceResult<int>.Failure(errors.ToArray());

        var product = mapper.Map<Product>(dto);
        product.Variants.Add(new ProductVariant
        {
            Sku = product.Sku,
            Title = "Default",
            StockQuantity = dto.InitialStock,
            IsDefault = true
        });
        await products.PostAsync(product, ct);
        logger.LogInformation("Product {ProductId} {Sku} created", product.Id, product.Sku);
        return ServiceResult<int>.Success(product.Id);
    }

    public async Task<ServiceResult> UpdateAsync(int id, ProductEditDto dto, CancellationToken ct = default)
    {
        Normalise(dto);
        var errors = await ValidateAsync(dto, id, ct);
        if (errors.Count > 0) return ServiceResult.Failure(errors.ToArray());

        var updated = await products.PatchAsync(id, product => mapper.Map(dto, product), ct);
        return updated is null ? ServiceResult.Failure("Product not found.") : ServiceResult.Success();
    }

    public async Task<ServiceResult> SetActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        if (isActive)
        {
            var product = await products.GetByIdAsync(id, includeInactive: true, ct);
            if (product is null) return ServiceResult.Failure("Product not found.");
            if (!await categories.ExistsAsync(c => c.Id == product.CategoryId, ct: ct))
                return ServiceResult.Failure("Its category is deactivated. Restore the category or move the product first.");
        }

        var done = isActive ? await products.RestoreAsync(id, ct) : await products.DeleteAsync(id, ct);
        return done ? ServiceResult.Success() : ServiceResult.Failure("Product not found.");
    }

    // ---------- Options and variants ----------
    public async Task<ServiceResult<int>> SaveOptionsAsync(int id, string? optionsText, CancellationToken ct = default)
    {
        var (parsed, errors) = OptionTextParser.ParseOptions(optionsText);
        var combinations = parsed.Aggregate(1, (n, o) => n * o.Values.Count);
        if (combinations > MaxVariants) errors.Add($"That makes {combinations} variants. Keep it to {MaxVariants} or fewer.");
        if (errors.Count > 0) return ServiceResult<int>.Failure(errors.ToArray());

        var product = await products.GetTrackedForEditAsync(id, ct);
        if (product is null) return ServiceResult<int>.Failure("Product not found.");

        // 1. Options and values: match by name, reactivate or add, deactivate the rest.
        var activeValuesByOption = new List<List<ProductOptionValue>>();
        for (var i = 0; i < parsed.Count; i++)
        {
            var input = parsed[i];
            var option = product.Options.FirstOrDefault(o => o.Name.Equals(input.Name, StringComparison.OrdinalIgnoreCase));
            if (option is null)
            {
                option = new ProductOption { Name = input.Name };
                product.Options.Add(option);
            }
            option.Name = input.Name;
            option.SortOrder = i;
            option.IsActive = true;

            var activeValues = new List<ProductOptionValue>();
            for (var j = 0; j < input.Values.Count; j++)
            {
                var valueInput = input.Values[j];
                var value = option.Values.FirstOrDefault(v => v.Value.Equals(valueInput.Value, StringComparison.OrdinalIgnoreCase));
                if (value is null)
                {
                    value = new ProductOptionValue { Value = valueInput.Value };
                    option.Values.Add(value);
                }
                value.Value = valueInput.Value;
                value.ColorHex = valueInput.ColorHex ?? (option.Name.Equals("Colour", StringComparison.OrdinalIgnoreCase) || option.Name.Equals("Color", StringComparison.OrdinalIgnoreCase) ? value.ColorHex : null);
                value.SortOrder = j;
                value.IsActive = true;
                activeValues.Add(value);
            }
            foreach (var stale in option.Values.Where(v => !activeValues.Contains(v))) stale.IsActive = false;
            activeValuesByOption.Add(activeValues);
        }
        foreach (var stale in product.Options.Where(o => !parsed.Any(p => p.Name.Equals(o.Name, StringComparison.OrdinalIgnoreCase))))
        {
            stale.IsActive = false;
            foreach (var value in stale.Values) value.IsActive = false;
        }

        // 2. Variants: one per combination of values.
        var created = 0;
        var keep = new List<ProductVariant>();
        var usedSkus = await products.GetVariantSkusStartingWithAsync(product.Sku, ct);

        if (activeValuesByOption.Count == 0)
        {
            var single = product.Variants.FirstOrDefault(v => !v.OptionValues.Any(l => l.IsActive));
            if (single is null)
            {
                single = new ProductVariant { Sku = UniqueSku(product.Sku, usedSkus), Title = "Default" };
                product.Variants.Add(single);
                created++;
            }
            single.Title = "Default";
            single.IsActive = true;
            keep.Add(single);
        }
        else
        {
            IEnumerable<List<ProductOptionValue>> combos = [[]];
            foreach (var values in activeValuesByOption)
                combos = combos.SelectMany(c => values.Select(v => new List<ProductOptionValue>(c) { v }));

            foreach (var combo in combos)
            {
                var variant = product.Variants.FirstOrDefault(v => !keep.Contains(v) && SameValues(v, combo));
                if (variant is null)
                {
                    var suffix = string.Join("-", combo.Select(v => SkuPart(v.Value)));
                    variant = new ProductVariant { Sku = UniqueSku($"{product.Sku}-{suffix}", usedSkus) };
                    foreach (var value in combo) variant.OptionValues.Add(new ProductVariantOptionValue { ProductOptionValue = value });
                    product.Variants.Add(variant);
                    created++;
                }
                variant.Title = string.Join(" / ", combo.Select(v => v.Value));
                variant.IsActive = true;
                keep.Add(variant);
            }
        }

        foreach (var variant in product.Variants)
        {
            if (!keep.Contains(variant)) variant.IsActive = false;
            variant.IsDefault = variant == keep[0];
        }

        await products.SaveAsync(ct);
        logger.LogInformation("Product {ProductId}: options saved, {Count} variants ({New} new)", id, keep.Count, created);
        return ServiceResult<int>.Success(created);
    }

    public async Task<ServiceResult> SaveVariantsAsync(int id, IReadOnlyList<ProductVariantUpdateDto> variants, CancellationToken ct = default)
    {
        var product = await products.GetTrackedForEditAsync(id, ct);
        if (product is null) return ServiceResult.Failure("Product not found.");

        var errors = new List<string>();
        foreach (var input in variants)
        {
            input.Sku = (input.Sku ?? string.Empty).Trim().ToUpperInvariant();
            var label = product.Variants.FirstOrDefault(v => v.Id == input.Id)?.Title ?? "A variant";
            if (input.Sku.Length == 0) errors.Add($"{label}: enter a SKU.");
            if (input.StockQuantity < 0) errors.Add($"{label}: stock can't be negative.");
            if (input.Price is <= 0) errors.Add($"{label}: leave the price empty to use the product price, or enter more than 0.");
            if (input.CompareAtPrice is decimal was && was <= (input.Price ?? product.Price)) errors.Add($"{label}: the \"was\" price must be higher than the price.");
            if (input.ProductImageId is int imageId && product.Images.All(i => i.Id != imageId || !i.IsActive)) input.ProductImageId = null;
            input.LowStockThreshold = Math.Max(0, input.LowStockThreshold);
        }

        var duplicates = variants.GroupBy(v => v.Sku).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        errors.AddRange(duplicates.Select(sku => $"The SKU {sku} is used twice."));
        var taken = await products.GetVariantSkusInUseAsync(variants.Select(v => v.Sku), variants.Select(v => v.Id), ct);
        errors.AddRange(taken.Select(sku => $"The SKU {sku} is already used by another product."));
        if (errors.Count > 0) return ServiceResult.Failure(errors.Distinct().ToArray());

        foreach (var input in variants)
        {
            var variant = product.Variants.FirstOrDefault(v => v.Id == input.Id);
            if (variant is not null) mapper.Map(input, variant);
        }

        await products.SaveAsync(ct);
        return ServiceResult.Success();
    }

    // ---------- Photos ----------
    public async Task<ServiceResult<int>> AddImagesAsync(int id, IReadOnlyList<UploadedFileDto> files, CancellationToken ct = default)
    {
        var product = await products.GetTrackedForEditAsync(id, ct);
        if (product is null) return ServiceResult<int>.Failure("Product not found.");
        if (files.Count == 0) return ServiceResult<int>.Failure("Choose one or more photos to upload.");

        var active = product.Images.Where(i => i.IsActive).ToList();
        if (active.Count + files.Count > MaxImages) return ServiceResult<int>.Failure($"A product can have up to {MaxImages} photos.");

        var errors = new List<string>();
        var sort = active.Count == 0 ? 0 : active.Max(i => i.SortOrder) + 1;
        var added = 0;
        foreach (var file in files)
        {
            var saved = await media.SaveImageAsync(file.Content, file.FileName, file.Length, "products", ct);
            if (!saved.Succeeded)
            {
                errors.Add($"{Path.GetFileName(file.FileName)}: {saved.Errors.FirstOrDefault()}");
                continue;
            }
            product.Images.Add(new ProductImage
            {
                Url = saved.Data!,
                AltText = product.Name,
                SortOrder = sort++,
                IsPrimary = active.Count == 0 && added == 0
            });
            added++;
        }

        if (added > 0) await products.SaveAsync(ct);
        return errors.Count > 0 && added == 0
            ? ServiceResult<int>.Failure(errors.ToArray())
            : ServiceResult<int>.Success(added);
    }

    public async Task<ServiceResult> UpdateImagesAsync(int id, IReadOnlyList<ProductImageUpdateDto> images, CancellationToken ct = default)
    {
        var product = await products.GetTrackedForEditAsync(id, ct);
        if (product is null) return ServiceResult.Failure("Product not found.");

        foreach (var input in images)
        {
            var image = product.Images.FirstOrDefault(i => i.Id == input.Id && i.IsActive);
            if (image is null) continue;
            input.AltText = string.IsNullOrWhiteSpace(input.AltText) ? null : input.AltText.Trim();
            mapper.Map(input, image);
        }
        await products.SaveAsync(ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> SetPrimaryImageAsync(int id, int imageId, CancellationToken ct = default)
    {
        var product = await products.GetTrackedForEditAsync(id, ct);
        var image = product?.Images.FirstOrDefault(i => i.Id == imageId && i.IsActive);
        if (product is null || image is null) return ServiceResult.Failure("Photo not found.");

        foreach (var other in product.Images) other.IsPrimary = other == image;
        await products.SaveAsync(ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> RemoveImageAsync(int id, int imageId, CancellationToken ct = default)
    {
        var product = await products.GetTrackedForEditAsync(id, ct);
        var image = product?.Images.FirstOrDefault(i => i.Id == imageId && i.IsActive);
        if (product is null || image is null) return ServiceResult.Failure("Photo not found.");

        image.IsActive = false;
        foreach (var variant in product.Variants.Where(v => v.ProductImageId == imageId)) variant.ProductImageId = null;
        if (image.IsPrimary)
        {
            image.IsPrimary = false;
            var next = product.Images.Where(i => i.IsActive).OrderBy(i => i.SortOrder).FirstOrDefault();
            if (next is not null) next.IsPrimary = true;
        }
        await products.SaveAsync(ct);
        return ServiceResult.Success();
    }

    // ---------- Rules ----------
    private static void Normalise(ProductEditDto dto)
    {
        dto.Name = dto.Name?.Trim() ?? string.Empty;
        dto.Sku = (dto.Sku ?? string.Empty).Trim().ToUpperInvariant();
        dto.Slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);
        dto.ShortDescription = string.IsNullOrWhiteSpace(dto.ShortDescription) ? null : dto.ShortDescription.Trim();
    }

    private async Task<List<string>> ValidateAsync(ProductEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (dto.Name.Length == 0) errors.Add("Enter the product name.");
        if (dto.Sku.Length == 0) errors.Add("Enter a SKU (your stock code).");
        if (dto.Price <= 0) errors.Add("Enter a price above 0.");
        if (dto.CompareAtPrice is decimal was && was <= dto.Price) errors.Add("The \"was\" price must be higher than the price (leave it empty when not on sale).");
        if (!await categories.ExistsAsync(c => c.Id == dto.CategoryId, ct: ct)) errors.Add("Choose a category.");
        if (dto.BrandId is int brandId && !await brands.ExistsAsync(b => b.Id == brandId, ct: ct)) errors.Add("That brand is not available.");
        if (await products.SlugExistsAsync(dto.Slug!, id, ct)) errors.Add($"Another product already uses the link \"{dto.Slug}\".");
        if (dto.Sku.Length > 0 && await products.SkuExistsAsync(dto.Sku, id, ct)) errors.Add($"Another product already uses the SKU {dto.Sku}.");
        return errors;
    }

    /// <summary>Whether the variant is exactly this combination of values.</summary>
    private static bool SameValues(ProductVariant variant, List<ProductOptionValue> combo)
    {
        var linked = variant.OptionValues.Where(l => l.IsActive).Select(l => l.ProductOptionValue).ToList();
        return linked.Count == combo.Count && combo.All(linked.Contains);
    }

    private static string SkuPart(string value)
    {
        var letters = new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        return letters.Length == 0 ? "X" : letters[..Math.Min(letters.Length, 8)];
    }

    private static string UniqueSku(string wanted, HashSet<string> used)
    {
        var sku = wanted.Length > 60 ? wanted[..60] : wanted;
        var candidate = sku;
        for (var n = 2; used.Contains(candidate); n++) candidate = $"{sku}-{n}";
        used.Add(candidate);
        return candidate;
    }
}
