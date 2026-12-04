using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Image upload used by the image fields on admin forms (returns the new image address).</summary>
[Route("admin/media")]
public class MediaController(IMediaService media) : AdminControllerBase
{
    [HttpPost("upload")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile? file, [FromForm] string? folder, CancellationToken ct)
    {
        if (file is null) return BadRequest(new { message = "Choose an image to upload." });

        await using var stream = file.OpenReadStream();
        var result = await media.SaveImageAsync(stream, file.FileName, file.Length, folder ?? "content", ct);
        return result.Succeeded
            ? Ok(new { url = result.Data })
            : BadRequest(new { message = result.Errors.FirstOrDefault() });
    }
}
