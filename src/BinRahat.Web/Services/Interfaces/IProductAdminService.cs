using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Product;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// The admin product editor: the product itself, its photos, its options (Size, Colour…) and the variants
/// built from them (one per combination, each with its own SKU, price, stock and photo). Nothing is deleted:
/// removed photos, options and variants are deactivated, so past orders keep pointing at them.
/// </summary>
public interface IProductAdminService
{
    Task<PagedResultDto<ProductAdminRowDto>> GetPageAsync(ProductAdminQueryDto query, CancellationToken ct = default);
    Task<ProductAdminDetailDto?> GetAsync(int id, CancellationToken ct = default);

    /// <summary>Creates the product with one default variant holding <see cref="ProductEditDto.InitialStock"/>.</summary>
    Task<ServiceResult<int>> CreateAsync(ProductEditDto dto, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(int id, ProductEditDto dto, CancellationToken ct = default);
    /// <summary>Soft delete (false) or restore (true).</summary>
    Task<ServiceResult> SetActiveAsync(int id, bool isActive, CancellationToken ct = default);

    /// <summary>
    /// Saves the options typed as text ("Size: S, M, L" per line) and rebuilds the variants: one per combination.
    /// Existing combinations keep their SKU, price and stock; new ones start with no stock; combinations that no
    /// longer exist are deactivated. With no options the product has a single default variant. Returns how many variants are new.
    /// </summary>
    Task<ServiceResult<int>> SaveOptionsAsync(int id, string? optionsText, CancellationToken ct = default);

    /// <summary>Saves the variants table (SKU, price, compare-at price, stock, low-stock alert, photo).</summary>
    Task<ServiceResult> SaveVariantsAsync(int id, IReadOnlyList<ProductVariantUpdateDto> variants, CancellationToken ct = default);

    /// <summary>Uploads photos and adds them after the existing ones. The first photo of a product becomes its main photo.</summary>
    Task<ServiceResult<int>> AddImagesAsync(int id, IReadOnlyList<UploadedFileDto> files, CancellationToken ct = default);
    Task<ServiceResult> UpdateImagesAsync(int id, IReadOnlyList<ProductImageUpdateDto> images, CancellationToken ct = default);
    Task<ServiceResult> SetPrimaryImageAsync(int id, int imageId, CancellationToken ct = default);
    /// <summary>Deactivates a photo (variants that used it fall back to the main photo).</summary>
    Task<ServiceResult> RemoveImageAsync(int id, int imageId, CancellationToken ct = default);
}
