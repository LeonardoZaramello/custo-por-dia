using CustoPorDia.Api.Auth;
using CustoPorDia.Api.Contracts;
using CustoPorDia.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using MySqlConnector;

namespace CustoPorDia.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder group = endpoints.MapGroup("/api/v1/auth").WithTags("Autenticação");

        group.MapPost("/register", Register)
            .WithName("Register")
            .WithSummary("Cria uma conta e devolve um access token JWT.")
            .AllowAnonymous();

        group.MapPost("/login", Login)
            .WithName("Login")
            .WithSummary("Autentica e devolve um access token JWT.")
            .AllowAnonymous();

        group.MapGet("/me", Me)
            .WithName("Me")
            .WithSummary("Retorna o usuário autenticado.")
            .RequireAuthorization();

        return endpoints;
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        IUserRepository users,
        IPasswordHasher<UserRecord> passwordHasher,
        JwtTokenService tokenService,
        CancellationToken cancellationToken)
    {
        Dictionary<string, string[]> errors = AuthValidation.ValidateRegister(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        string email = AuthValidation.NormalizeEmail(request.Email!);
        UserRecord? existing = await users.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            return EmailAlreadyExists();
        }

        UserRecord user = new UserRecord
        {
            Id = Guid.NewGuid(),
            Name = request.Name!.Trim(),
            Email = email,
            CreatedAtUtc = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password!);

        try
        {
            await users.CreateAsync(user, cancellationToken);
        }
        catch (MySqlException exception) when (exception.Number == 1062)
        {
            return EmailAlreadyExists();
        }

        IssuedToken token = tokenService.Create(user);

        return Results.Created(
            "/api/v1/auth/me",
            new AuthResponse(
                token.AccessToken,
                "Bearer",
                token.ExpiresAtUtc,
                AuthResponseFactory.ToUserResponse(user)));
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        IUserRepository users,
        IPasswordHasher<UserRecord> passwordHasher,
        JwtTokenService tokenService,
        CancellationToken cancellationToken)
    {
        Dictionary<string, string[]> errors = AuthValidation.ValidateLogin(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        string email = AuthValidation.NormalizeEmail(request.Email!);
        UserRecord? user = await users.GetByEmailAsync(email, cancellationToken);

        if (user is null)
        {
            return InvalidCredentials();
        }

        PasswordVerificationResult verification = passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password!);

        if (verification == PasswordVerificationResult.Failed)
        {
            return InvalidCredentials();
        }

        IssuedToken token = tokenService.Create(user);

        return Results.Ok(new AuthResponse(
            token.AccessToken,
            "Bearer",
            token.ExpiresAtUtc,
            AuthResponseFactory.ToUserResponse(user)));
    }

    private static async Task<IResult> Me(
        HttpContext httpContext,
        IUserRepository users,
        CancellationToken cancellationToken)
    {
        if (httpContext.User.GetUserId() is not { } userId)
        {
            return Results.Unauthorized();
        }

        UserRecord? user = await users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(AuthResponseFactory.ToUserResponse(user));
    }

    private static IResult InvalidCredentials() => Results.Json(
        new { message = "E-mail ou senha inválidos." },
        statusCode: StatusCodes.Status401Unauthorized);

    private static IResult EmailAlreadyExists() => Results.Conflict(
        new { message = "Já existe uma conta com este e-mail." });
}
