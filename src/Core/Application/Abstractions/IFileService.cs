using Microsoft.AspNetCore.Http;

namespace Application.Abstractions;

public interface IFileService
{
    /// <summary>Saves an uploaded image and returns its public URL (e.g. /uploads/abc.png).</summary>
    Task<string> UploadImageAsync(IFormFile file, CancellationToken cancellationToken = default);
    /// <summary>Deletes a file previously returned by UploadImageAsync; ignores external URLs.</summary>
    Task RemoveFileAsync(string? url);
}
