using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

namespace Presentation.Extensions;

public static class UserContextExtension
{
    /// <summary>The signed-in reader's id on endpoints that also allow anonymous visitors.</summary>
    public static async Task<Guid?> OptionalReaderId(this HttpContext context)
    {
        var result = await context.AuthenticateAsync(AuthSchemes.User);
        return result.Succeeded ? result.Principal.GetUserId() : null;
    }
}
