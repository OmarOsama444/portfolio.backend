using System.Security.Claims;
using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Presentation.Extensions;

namespace Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("login")]
    [EnableRateLimiting(PresentationDependencyInjection.LoginRateLimitPolicy)]
    public async Task<AdminResponse> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await auth.ValidateCredentials(request, ct);
        await SignIn(user.Id, user.Email);
        return new AdminResponse(user.Id, user.Email);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<AdminResponse> Me()
    {
        var user = await auth.Get(User.GetUserId());
        return new AdminResponse(user.Id, user.Email);
    }

    [Authorize]
    [HttpPut("/api/admin/account")]
    public async Task<AdminResponse> ChangeAccount(ChangeAccountRequest request, CancellationToken ct)
    {
        var user = await auth.ChangeAccount(User.GetUserId(), request, ct);
        await SignIn(user.Id, user.Email); // refresh cookie with the new email
        return new AdminResponse(user.Id, user.Email);
    }

    private Task SignIn(Guid id, string email) =>
        HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, id.ToString()), new Claim(ClaimTypes.Email, email)],
                CookieAuthenticationDefaults.AuthenticationScheme)));
}
