using Application.Dtos.Responses;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/content")]
public class ContentController(ContentService content) : ControllerBase
{
    [HttpGet]
    public Task<SiteContentResponse> Get(CancellationToken ct) => content.Get(ct);
}
