using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Presentation;

namespace Api.Extensions;

public static class AuthExtension
{
    public static IServiceCollection AddAdminAuth(this IServiceCollection services, IConfiguration configuration, IHostEnvironment env)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(o =>
            {
                o.Cookie.Name = "portfolio_admin";
                o.Cookie.HttpOnly = true;
                o.Cookie.SameSite = SameSiteMode.Strict; // also our CSRF defence: the cookie never rides cross-site requests
                // Secure flag follows the request: set over HTTPS, omitted over plain HTTP (browsers drop Secure cookies on http://).
                o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                o.ExpireTimeSpan = TimeSpan.FromDays(7);
                o.SlidingExpiration = true;
                // API: answer 401/403 instead of redirecting to a login page.
                o.Events.OnRedirectToLogin = ctx =>
                {
                    ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return ctx.Response.WriteAsJsonAsync(new { code = "NOT_AUTHENTICATED", status = 401, message = "NOT_AUTHENTICATED_401" });
                };
                o.Events.OnRedirectToAccessDenied = ctx =>
                {
                    ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return ctx.Response.WriteAsJsonAsync(new { code = "FORBIDDEN", status = 403, message = "FORBIDDEN_403" });
                };
            });
        services.AddAuthorization();

        var permitPerMinute = configuration.GetValue("RateLimit:LoginPerMinute", 5);
        services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            // shortcut: keyed on the connection IP; behind a reverse proxy add UseForwardedHeaders or every user shares one bucket.
            o.AddPolicy(PresentationDependencyInjection.LoginRateLimitPolicy, ctx =>
                RateLimitPartition.GetFixedWindowLimiter(
                    ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = permitPerMinute, Window = TimeSpan.FromMinutes(1) }));
        });
        return services;
    }
}
