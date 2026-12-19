using Application.Abstractions;
using Application.Dtos.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/admin/uploads")]
public class AdminUploadsController(IFileService files) : ControllerBase
{
    [HttpPost]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<UploadResponse> Upload(IFormFile file, CancellationToken ct) =>
        new(await files.UploadImageAsync(file, ct));
}
