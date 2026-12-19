using System.Security.Claims;
using Application.Exceptions;

namespace Presentation.Extensions;

public static class ClaimsExtension
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claim, out var id) ? id : throw new NotAuthorizedException("INVALID_SESSION");
    }
}
