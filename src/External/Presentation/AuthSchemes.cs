using Microsoft.AspNetCore.Authentication.Cookies;

namespace Presentation;

/// <summary>
/// Admin and readers use separate cookies, so a reader's session can never reach /api/admin.
/// The admin cookie stays the default scheme (plain [Authorize] = admin).
/// </summary>
public static class AuthSchemes
{
    public const string Admin = CookieAuthenticationDefaults.AuthenticationScheme;
    public const string User = "User";
    /// <summary>Short-lived cookie holding the Google/Facebook result until we sign the reader in.</summary>
    public const string External = "External";
    public const string UserPolicy = "UserPolicy";

    public const string FormsRateLimitPolicy = "forms";
}
