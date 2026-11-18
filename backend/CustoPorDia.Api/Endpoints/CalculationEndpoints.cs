using CustoPorDia.Api.Contracts;
using CustoPorDia.Domain;

namespace CustoPorDia.Api.Endpoints;

public static class CalculationEndpoints
{
    public static IEndpointRouteBuilder MapCalculationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/v1/calculations", Calculate)
            .WithName("CalculateSalary")
            .WithTags("Cálculos")
            .WithSummary("Calcula o valor do dia, da hora, do minuto e da semana.")
            .RequireAuthorization();

        return endpoints;
    }

    private static IResult Calculate(CalculationRequest request)
    {
        Dictionary<string, string[]> errors = RequestValidation.Validate(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        SalaryBreakdown breakdown = SalaryCalculator.Calculate(request.ToInputs());
        return Results.Ok(CalculationResponse.From(breakdown));
    }
}
