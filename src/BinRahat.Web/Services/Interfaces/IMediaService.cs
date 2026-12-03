using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Saves images uploaded in the admin under wwwroot/uploads and returns their web address.</summary>
public interface IMediaService
{
    /// <summary>Checks the file really is a JPEG, PNG, WebP or GIF under the size limit, then saves it.</summary>
    Task<ServiceResult<string>> SaveImageAsync(Stream content, string fileName, long length, string folder, CancellationToken ct = default);
}
