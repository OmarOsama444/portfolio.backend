using Application.Abstractions;
using Application.Exceptions;
using Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class LocalFileService(IOptions<UploadOptions> options, IHostEnvironment env) : IFileService
{
    public const string UrlPrefix = "/uploads/";

    // Raster formats only: SVG can carry script, so it is never accepted.
    private static readonly Dictionary<string, byte[][]> Signatures = new()
    {
        [".png"] = [[0x89, 0x50, 0x4E, 0x47]],
        [".jpg"] = [[0xFF, 0xD8, 0xFF]],
        [".jpeg"] = [[0xFF, 0xD8, 0xFF]],
        [".gif"] = [[0x47, 0x49, 0x46, 0x38]],
        [".webp"] = [[0x52, 0x49, 0x46, 0x46]], // "RIFF"; bytes 8-11 checked below
    };

    public string Folder => Path.Combine(env.ContentRootPath, options.Value.Path);

    public async Task<string> UploadImageAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length == 0) throw new BadRequestException("FILE_EMPTY");
        if (file.Length > options.Value.MaxBytes) throw new BadRequestException("FILE_TOO_LARGE", options.Value.MaxBytes);
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Signatures.TryGetValue(ext, out var sigs)) throw new BadRequestException("FILE_TYPE_NOT_ALLOWED", ext);

        var header = new byte[12];
        await using (var s = file.OpenReadStream()) await s.ReadAtLeastAsync(header, header.Length, false, cancellationToken);
        var ok = sigs.Any(sig => header.AsSpan().StartsWith(sig))
                 && (ext != ".webp" || header.AsSpan(8, 4).SequenceEqual("WEBP"u8));
        if (!ok) throw new BadRequestException("FILE_CONTENT_MISMATCH");

        Directory.CreateDirectory(Folder);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using (var target = File.Create(Path.Combine(Folder, name)))
        await using (var source = file.OpenReadStream())
            await source.CopyToAsync(target, cancellationToken);
        return UrlPrefix + name;
    }

    public Task RemoveFileAsync(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith(UrlPrefix)) return Task.CompletedTask;
        var name = Path.GetFileName(url); // strips any ../ so only files inside Folder can be deleted
        var path = Path.Combine(Folder, name);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }
}
