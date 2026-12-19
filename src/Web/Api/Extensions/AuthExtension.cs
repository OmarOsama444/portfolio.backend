using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Presentation;

namespace Api.Extensions;

public static class AuthExtension
{
    public static IServiceCollection AddAdminAuth(this IServiceCollection services, IConfiguration configuration, IHostEnvironment env)
    {
        // Admin cookie stays the default scheme, so plain [Authorize] means "admin".
        var auth = services.AddAuthentication(AuthSchemes.Admin)
            .AddCookie(AuthSchemes.Admin, o => ConfigureApiCookie(o, "portfolio_admin", TimeSpan.FromDays(7)))
            .AddCookie(AuthSchemes.User, o => ConfigureApiCookie(o, "portfolio_user", TimeSpan.FromDays(30)))
            .AddCookie(AuthSchemes.External, o =>
            {
                o.Cookie.Name = "portfolio_external";
                o.Cookie.HttpOnly = true;
                o.Cookie.SameSite = SameSiteMode.Lax; // must survive the redirect back from Google/Facebook
                o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                o.ExpireTimeSpan = TimeSpan.FromMinutes(10);
            });

        // Social logins are only registered when their keys are configured, so the app runs without them.
        var google = configuration.GetSection("Authentication:Google");
        if (!string.IsNullOrEmpty(google["ClientId"]))
        {
            auth.AddGoogle(o =>
            {
                o.ClientId = google["ClientId"]!;
                o.ClientSecret = google["ClientSecret"]!;
                o.SignInScheme = AuthSchemes.External;
                o.ClaimActions.MapJsonKey("picture", "picture");
                ConfigureCorrelation(o);
            });
        }
        var facebook = configuration.GetSection("Authentication:Facebook");
        if (!string.IsNullOrEmpty(facebook["AppId"]))
        {
            auth.AddFacebook(o =>
            {
                o.AppId = facebook["AppId"]!;
                o.AppSecret = facebook["AppSecret"]!;
                o.SignInScheme = AuthSchemes.External;
                ConfigureCorrelation(o);
            });
        }

        services.AddAuthorization(o => o.AddPolicy(AuthSchemes.UserPolicy, p =>
            p.AddAuthenticationSchemes(AuthSchemes.User).RequireAuthenticatedUser()));

        var loginPerMinute = configuration.GetValue("RateLimit:LoginPerMinute", 5);
        var formsPerMinute = configuration.GetValue("RateLimit:FormsPerMinute", 10);
        services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            // shortcut: keyed on the connection IP; behind a reverse proxy add UseForwardedHeaders or every user shares one bucket.
            o.AddPolicy(PresentationDependencyInjection.LoginRateLimitPolicy, ctx => PerIp(ctx, loginPerMinute));
            o.AddPolicy(AuthSchemes.FormsRateLimitPolicy, ctx => PerIp(ctx, formsPerMinute));
        });
        return services;
    }

    private static RateLimitPartition<string> PerIp(HttpContext ctx, int permitPerMinute) =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = permitPerMinute, Window = TimeSpan.FromMinutes(1) });

    private static void ConfigureApiCookie(CookieAuthenticationOptions o, string name, TimeSpan lifetime)
    {
        o.Cookie.Name = name;
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Strict; // also our CSRF defence: the cookie never rides cross-site requests
        // Secure flag follows the request: set over HTTPS, omitted over plain HTTP (browsers drop Secure cookies on http://).
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.ExpireTimeSpan = lifetime;
        o.SlidingExpiration = true;
        // API: answer 401/403 with JSON instead of redirecting to a login page.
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
    }

    /// <summary>Lax (not None) correlation cookies work over plain HTTP too; the provider redirect back is a top-level GET.</summary>
    private static void ConfigureCorrelation(RemoteAuthenticationOptions o)
    {
        o.CorrelationCookie.SameSite = SameSiteMode.Lax;
        o.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    }
}
