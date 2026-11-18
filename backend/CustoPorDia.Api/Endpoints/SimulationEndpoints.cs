using CustoPorDia.Api.Auth;
using CustoPorDia.Api.Contracts;
using CustoPorDia.Api.Data;
using CustoPorDia.Domain;

namespace CustoPorDia.Api.Endpoints;

public static class SimulationEndpoints
{
    public static IEndpointRouteBuilder MapSimulationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/v1/simulations", Save)
            .WithName("SaveSimulation")
            .WithTags("Simulações")
            .WithSummary("Calcula e salva uma simulação do usuário autenticado.")
            .RequireAuthorization();

        endpoints.MapGet("/api/v1/simulations", List)
            .WithName("ListSimulations")
            .WithTags("Simulações")
            .WithSummary("Lista as simulações mais recentes do usuário autenticado.")
            .RequireAuthorization();

        endpoints.MapGet("/api/v1/simulations/{id}", GetById)
            .WithName("GetSimulation")
            .WithTags("Simulações")
            .WithSummary("Busca uma simulação do usuário autenticado.")
            .RequireAuthorization();

        endpoints.MapDelete("/api/v1/simulations/{id}", Delete)
            .WithName("DeleteSimulation")
            .WithTags("Simulações")
            .WithSummary("Remove uma simulação do usuário autenticado.")
            .RequireAuthorization();

        return endpoints;
    }

    private static async Task<IResult> Save(
        SaveSimulationRequest request,
        HttpContext httpContext,
        ISimulationRepository repository,
        CancellationToken cancellationToken)
    {
        if (httpContext.User.GetUserId() is not { } userId)
        {
            return Results.Unauthorized();
        }

        Dictionary<string, string[]> errors = RequestValidation.Validate(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        DateTime now = DateTime.UtcNow;
        string label = string.IsNullOrWhiteSpace(request.Label)
            ? $"Simulação de {now:dd/MM/yyyy HH:mm} UTC"
            : request.Label.Trim();

        SimulationRecord record = new SimulationRecord
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Label = label,
            GrossMonthlySalary = request.GrossMonthlySalary,
            WorkingDaysPerMonth = request.WorkingDaysPerMonth,
            HoursPerDay = request.HoursPerDay,
            DiscountPercent = request.DiscountPercent,
            EmployerChargesPercent = request.EmployerChargesPercent,
            ItemPrice = request.ItemPrice,
            CreatedAtUtc = now
        };

        await repository.AddAsync(record, cancellationToken);

        SalaryBreakdown breakdown = SalaryCalculator.Calculate(record.ToInputs());
        SimulationResponse response = SimulationResponse.From(record, breakdown);

        return Results.Created($"/api/v1/simulations/{record.Id}", response);
    }

    private static async Task<IResult> List(
        HttpContext httpContext,
        ISimulationRepository repository,
        CancellationToken cancellationToken,
        int limit = 20)
    {
        if (httpContext.User.GetUserId() is not { } userId)
        {
            return Results.Unauthorized();
        }

        if (limit is < 1 or > 100)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["limit"] = ["O limite deve ficar entre 1 e 100."]
            });
        }

        IReadOnlyList<SimulationRecord> records = await repository.ListAsync(userId, limit, cancellationToken);

        IEnumerable<SimulationResponse> response = records.Select(record =>
            SimulationResponse.From(record, SalaryCalculator.Calculate(record.ToInputs())));

        return Results.Ok(response);
    }

    private static async Task<IResult> GetById(
        string id,
        HttpContext httpContext,
        ISimulationRepository repository,
        CancellationToken cancellationToken)
    {
        if (httpContext.User.GetUserId() is not { } userId)
        {
            return Results.Unauthorized();
        }

        if (!Guid.TryParse(id, out Guid simulationId))
        {
            return Results.NotFound();
        }

        SimulationRecord? record = await repository.GetByIdAsync(userId, simulationId, cancellationToken);
        if (record is null)
        {
            return Results.NotFound();
        }

        SalaryBreakdown breakdown = SalaryCalculator.Calculate(record.ToInputs());
        return Results.Ok(SimulationResponse.From(record, breakdown));
    }

    private static async Task<IResult> Delete(
        string id,
        HttpContext httpContext,
        ISimulationRepository repository,
        CancellationToken cancellationToken)
    {
        if (httpContext.User.GetUserId() is not { } userId)
        {
            return Results.Unauthorized();
        }

        if (!Guid.TryParse(id, out Guid simulationId))
        {
            return Results.NotFound();
        }

        bool deleted = await repository.DeleteAsync(userId, simulationId, cancellationToken);
        return deleted ? Results.NoContent() : Results.NotFound();
    }
}
