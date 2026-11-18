using Dapper;
using MySqlConnector;

namespace CustoPorDia.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health/live", () => Results.Ok(new { status = "ok" }));

        endpoints.MapGet("/health", CheckDatabase);
        endpoints.MapGet("/health/ready", CheckDatabase);

        return endpoints;
    }

    private static async Task<IResult> CheckDatabase(
        MySqlDataSource dataSource,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        try
        {
            await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);
            await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT 1",
                cancellationToken: cancellationToken));

            return Results.Ok(new { status = "healthy", database = "up" });
        }
        catch (Exception exception)
        {
            loggerFactory
                .CreateLogger("Health")
                .LogError(exception, "Falha ao verificar a conexão com o MySQL.");

            return Results.Json(
                new { status = "unhealthy", database = "down" },
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
