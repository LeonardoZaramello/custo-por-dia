using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CustoPorDia.Api.Auth;

public static class CurrentUserExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal principal)
    {
        string? subject = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(subject, out Guid userId) ? userId : null;
    }
}
