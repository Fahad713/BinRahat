using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Media;

/// <summary>
/// Stores uploads on the web server's disk: wwwroot/uploads/{folder}/{yyyy-MM}/{random}.{ext}.
/// The file type is checked from its first bytes, not its name, so only real images are kept.
/// </summary>
public class LocalMediaService(IWebHostEnvironment environment, ILogger<LocalMediaService> logger) : IMediaService
{
    public const long MaxBytes = 5 * 1024 * 1024;
    private static readonly string[] Folders = ["products", "categories", "brands", "slides", "testimonials", "blog", "content"];

    public async Task<ServiceResult<string>> SaveImageAsync(Stream content, string fileName, long length, string folder, CancellationToken ct = default)
    {
        if (length <= 0) return ServiceResult<string>.Failure("The file is empty.");
        if (length > MaxBytes) return ServiceResult<string>.Failure("Images must be 5 MB or smaller.");

        folder = Folders.Contains(folder) ? folder : "content";

        var header = new byte[12];
        var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        var extension = DetectExtension(header.AsSpan(0, read));
        if (extension is null) return ServiceResult<string>.Failure("Upload a JPG, PNG, WebP or GIF image.");

        var month = DateTime.UtcNow.ToString("yyyy-MM");
        var relativeDir = Path.Combine("uploads", folder, month);
        var absoluteDir = Path.Combine(environment.WebRootPath, relativeDir);
        Directory.CreateDirectory(absoluteDir);

        var name = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(absoluteDir, name);
        await using (var file = File.Create(path))
        {
            await file.WriteAsync(header.AsMemory(0, read), ct);
            await content.CopyToAsync(file, ct);
        }

        logger.LogInformation("Saved upload {Original} as {Path}", Path.GetFileName(fileName), path);
        return ServiceResult<string>.Success($"/uploads/{folder}/{month}/{name}");
    }

    /// <summary>Recognises the image formats browsers show, by their magic numbers.</summary>
    public static string? DetectExtension(ReadOnlySpan<byte> b)
    {
        if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return ".jpg";
        if (b.Length >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return ".png";
        if (b.Length >= 6 && b[0] == 0x47 && b[1] == 0x49 && b[2] == 0x46 && b[3] == 0x38) return ".gif";
        if (b.Length >= 12 && b[0] == 0x52 && b[1] == 0x49 && b[2] == 0x46 && b[3] == 0x46 &&
            b[8] == 0x57 && b[9] == 0x45 && b[10] == 0x42 && b[11] == 0x50) return ".webp";
        return null;
    }
}
