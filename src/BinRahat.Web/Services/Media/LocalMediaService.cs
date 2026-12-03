using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Services.Interfaces;
using SkiaSharp;

namespace BinRahat.Web.Services.Media;

/// <summary>
/// Stores uploads on the web server's disk: wwwroot/uploads/{folder}/{yyyy-MM}/{random}.webp.
/// The file type is checked from its first bytes, not its name, so only real images are kept. Photos are
/// shrunk to at most <see cref="MaxSide"/> pixels on the long side and saved as WebP, which is usually
/// 3 to 10 times smaller than a phone's JPEG, so pages load fast. GIFs are kept as they are (animation).
/// </summary>
public class LocalMediaService(IWebHostEnvironment environment, ILogger<LocalMediaService> logger) : IMediaService
{
    public const long MaxBytes = 5 * 1024 * 1024;
    public const int MaxSide = 2000;
    public const int WebpQuality = 82;
    private static readonly string[] Folders = ["products", "categories", "brands", "slides", "testimonials", "blog", "content"];

    public async Task<ServiceResult<string>> SaveImageAsync(Stream content, string fileName, long length, string folder, CancellationToken ct = default)
    {
        if (length <= 0) return ServiceResult<string>.Failure("The file is empty.");
        if (length > MaxBytes) return ServiceResult<string>.Failure("Images must be 5 MB or smaller.");

        folder = Folders.Contains(folder) ? folder : "content";

        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, ct);
        var bytes = buffer.ToArray();
        var extension = DetectExtension(bytes);
        if (extension is null) return ServiceResult<string>.Failure("Upload a JPG, PNG, WebP or GIF image.");

        var output = extension == ".gif" ? bytes : Optimise(bytes);
        if (output is null) return ServiceResult<string>.Failure("This image could not be read. Try saving it again as JPG or PNG.");
        if (extension != ".gif") extension = ".webp";

        var month = DateTime.UtcNow.ToString("yyyy-MM");
        var absoluteDir = Path.Combine(environment.WebRootPath, "uploads", folder, month);
        Directory.CreateDirectory(absoluteDir);

        var name = $"{Guid.NewGuid():N}{extension}";
        await File.WriteAllBytesAsync(Path.Combine(absoluteDir, name), output, ct);

        logger.LogInformation("Saved upload {Original} ({Before} KB) as {Name} ({After} KB)",
            Path.GetFileName(fileName), bytes.Length / 1024, name, output.Length / 1024);
        return ServiceResult<string>.Success($"/uploads/{folder}/{month}/{name}");
    }

    /// <summary>Turns the photo upright, shrinks it if needed and encodes it as WebP. Null when it can't be decoded.</summary>
    public static byte[]? Optimise(byte[] bytes)
    {
        using var codec = SKCodec.Create(new SKMemoryStream(bytes));
        if (codec is null) return null;

        using var decoded = SKBitmap.Decode(codec);
        if (decoded is null) return null;

        using var upright = ApplyOrientation(decoded, codec.EncodedOrigin);
        var bitmap = upright ?? decoded;

        var scale = Math.Min(1.0, (double)MaxSide / Math.Max(bitmap.Width, bitmap.Height));
        using var resized = scale < 1.0
            ? bitmap.Resize(new SKImageInfo((int)Math.Round(bitmap.Width * scale), (int)Math.Round(bitmap.Height * scale)), new SKSamplingOptions(SKCubicResampler.Mitchell))
            : null;

        using var image = SKImage.FromBitmap(resized ?? bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Webp, WebpQuality);
        return data?.ToArray();
    }

    /// <summary>Phone photos are often stored sideways with an orientation flag; this draws them the right way up.</summary>
    private static SKBitmap? ApplyOrientation(SKBitmap source, SKEncodedOrigin origin)
    {
        if (origin is SKEncodedOrigin.TopLeft or SKEncodedOrigin.Default) return null;

        var swap = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var result = new SKBitmap(swap ? source.Height : source.Width, swap ? source.Width : source.Height);
        using var canvas = new SKCanvas(result);
        switch (origin)
        {
            case SKEncodedOrigin.TopRight: canvas.Scale(-1, 1, result.Width / 2f, 0); break;
            case SKEncodedOrigin.BottomRight: canvas.RotateDegrees(180, result.Width / 2f, result.Height / 2f); break;
            case SKEncodedOrigin.BottomLeft: canvas.Scale(1, -1, 0, result.Height / 2f); break;
            case SKEncodedOrigin.RightTop: canvas.Translate(result.Width, 0); canvas.RotateDegrees(90); break;
            case SKEncodedOrigin.LeftBottom: canvas.Translate(0, result.Height); canvas.RotateDegrees(270); break;
            case SKEncodedOrigin.LeftTop: canvas.Scale(-1, 1); canvas.RotateDegrees(90); break;
            case SKEncodedOrigin.RightBottom: canvas.Translate(result.Width, result.Height); canvas.Scale(-1, 1); canvas.RotateDegrees(270); break;
        }
        canvas.DrawBitmap(source, 0, 0);
        return result;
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
