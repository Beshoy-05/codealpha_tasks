using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using EventRegistration.Application.Common.Exceptions;

namespace EventRegistration.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetRequiredUserId(this ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedException("User identity could not be determined from the access token.");
        }

        return userId;
    }
}
