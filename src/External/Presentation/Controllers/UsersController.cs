using System.Security.Claims;
using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Presentation.Extensions;

namespace Presentation.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(UserAuthService users, IAuthenticationSchemeProvider schemes) : ControllerBase
{
    private static readonly string[] SocialProviders = ["Google", "Facebook"];

    [HttpGet("me")]
    public async Task<MeResponse> Me(CancellationToken ct)
    {
        var id = await HttpContext.OptionalReaderId();
        if (id is null) return new MeResponse(null);
        try
        {
            return new MeResponse(await users.ToResponse(await users.Get(id.Value), ct));
        }
        catch (Application.Exceptions.NotAuthorizedException)
        {
            await HttpContext.SignOutAsync(AuthSchemes.User); // cookie for a user that no longer exists
            return new MeResponse(null);
        }
    }

    /// <summary>Which social logins are configured, so the UI only shows working buttons.</summary>
    [HttpGet("providers")]
    public async Task<string[]> Providers() =>
        [.. (await schemes.GetAllSchemesAsync()).Select(s => s.Name).Where(SocialProviders.Contains)];

    [HttpPost("register")]
    [EnableRateLimiting(AuthSchemes.FormsRateLimitPolicy)]
    public async Task<UserResponse> Register(RegisterRequest request, CancellationToken ct)
    {
        var user = await users.Register(request, ct);
        await SignIn(user);
        return await users.ToResponse(user, ct);
    }

    [HttpPost("login")]
    [EnableRateLimiting(PresentationDependencyInjection.LoginRateLimitPolicy)]
    public async Task<UserResponse> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await users.Login(request, ct);
        await SignIn(user);
        return await users.ToResponse(user, ct);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AuthSchemes.User);
        return NoContent();
    }

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail(TokenRequest request, CancellationToken ct)
    {
        await users.ConfirmEmail(request.Token, ct);
        return NoContent();
    }

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpPost("resend-confirmation")]
    [EnableRateLimiting(AuthSchemes.FormsRateLimitPolicy)]
    public async Task<IActionResult> ResendConfirmation(CancellationToken ct)
    {
        await users.SendConfirmation(await users.Get(User.GetUserId()), ct);
        return NoContent();
    }

    [HttpPost("forgot-password")]
    [EnableRateLimiting(AuthSchemes.FormsRateLimitPolicy)]
    public async Task<IActionResult> ForgotPassword(EmailRequest request, CancellationToken ct)
    {
        await users.ForgotPassword(request.Email, ct);
        return NoContent();
    }

    [HttpPost("reset-password")]
    [EnableRateLimiting(AuthSchemes.FormsRateLimitPolicy)]
    public async Task<UserResponse> ResetPassword(ResetPasswordRequest request, CancellationToken ct)
    {
        var user = await users.ResetPassword(request, ct);
        await SignIn(user);
        return await users.ToResponse(user, ct);
    }

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpPut("me")]
    public async Task<UserResponse> UpdateMe(UpdateMeRequest request, CancellationToken ct)
    {
        var user = await users.UpdateProfile(User.GetUserId(), request, ct);
        await SignIn(user);
        return await users.ToResponse(user, ct);
    }

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken ct)
    {
        await users.ChangePassword(User.GetUserId(), request, ct);
        return NoContent();
    }

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpPut("me/newsletter")]
    public async Task<IActionResult> Newsletter(NewsletterToggleRequest request, CancellationToken ct)
    {
        await users.SetNewsletter(User.GetUserId(), request.Subscribed, ct);
        return NoContent();
    }

    // ---- Google / Facebook ----

    [HttpGet("external/{provider}")]
    public async Task<IActionResult> External(string provider, string? returnUrl)
    {
        if (!SocialProviders.Contains(provider) || await schemes.GetSchemeAsync(provider) is null) return NotFound();
        var props = new AuthenticationProperties
        {
            RedirectUri = Url.Action(nameof(ExternalCallback), new { returnUrl = SafeReturnUrl(returnUrl) }),
        };
        props.Items["provider"] = provider; // travels inside the protected state, not the query string
        return Challenge(props, provider);
    }

    [HttpGet("external-callback")]
    public async Task<IActionResult> ExternalCallback(string? returnUrl, CancellationToken ct)
    {
        var target = SafeReturnUrl(returnUrl);
        var result = await HttpContext.AuthenticateAsync(AuthSchemes.External);
        await HttpContext.SignOutAsync(AuthSchemes.External);
        if (!result.Succeeded || result.Properties?.Items.TryGetValue("provider", out var provider) != true || provider is null)
            return LocalRedirect("/signin?error=external");

        var p = result.Principal!;
        var key = p.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(key)) return LocalRedirect("/signin?error=external");
        try
        {
            var user = await users.ExternalLogin(provider, key, p.FindFirstValue(ClaimTypes.Email), p.FindFirstValue(ClaimTypes.Name), p.FindFirstValue("picture"), ct);
            await SignIn(user);
        }
        catch (Application.Exceptions.BadRequestException)
        {
            return LocalRedirect("/signin?error=email");
        }
        return LocalRedirect(target);
    }

    /// <summary>Only same-site paths, so the login flow can't be used as an open redirect.</summary>
    private string SafeReturnUrl(string? url) => !string.IsNullOrEmpty(url) && Url.IsLocalUrl(url) ? url : "/blog";

    private Task SignIn(User user) =>
        HttpContext.SignInAsync(AuthSchemes.User, new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.DisplayName)],
            AuthSchemes.User)));
}
