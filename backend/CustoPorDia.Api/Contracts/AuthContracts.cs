using CustoPorDia.Api.Data;

namespace CustoPorDia.Api.Contracts;

public sealed record RegisterRequest(string? Name, string? Email, string? Password);

public sealed record LoginRequest(string? Email, string? Password);

public sealed record AuthUserResponse(string Id, string Name, string Email);

public sealed record AuthResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAtUtc,
    AuthUserResponse User);

public static class AuthResponseFactory
{
    public static AuthUserResponse ToUserResponse(UserRecord user) => new(
        user.Id.ToString("D"),
        user.Name,
        user.Email);
}
