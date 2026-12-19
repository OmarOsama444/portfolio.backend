using Application.Dtos.Requests;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Presentation.Controllers;

[ApiController]
[Route("api/newsletter")]
public class NewsletterController(NewsletterService newsletter) : ControllerBase
{
    [HttpPost("subscribe")]
    [EnableRateLimiting(AuthSchemes.FormsRateLimitPolicy)]
    public async Task<IActionResult> Subscribe(EmailRequest request, CancellationToken ct)
    {
        await newsletter.Subscribe(request.Email, ct);
        return NoContent();
    }

    [HttpPost("confirm")]
    public async Task<IActionResult> Confirm(TokenRequest request, CancellationToken ct)
    {
        await newsletter.Confirm(request.Token, ct);
        return NoContent();
    }

    [HttpPost("unsubscribe")]
    public async Task<IActionResult> Unsubscribe(TokenRequest request, CancellationToken ct)
    {
        await newsletter.Unsubscribe(request.Token, ct);
        return NoContent();
    }
}
