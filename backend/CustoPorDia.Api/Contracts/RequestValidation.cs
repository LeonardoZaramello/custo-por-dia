namespace CustoPorDia.Api.Contracts;

public static class RequestValidation
{
    private const decimal MaxMoney = 1_000_000_000m;

    public static Dictionary<string, string[]> Validate(CalculationRequest request)
    {
        Dictionary<string, string[]> errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        AddIf(errors, request.GrossMonthlySalary < 0 || request.GrossMonthlySalary > MaxMoney,
            "grossMonthlySalary", "O salário deve ficar entre R$ 0,00 e R$ 1 bilhão.");

        AddIf(errors, request.WorkingDaysPerMonth is < 1 or > 31,
            "workingDaysPerMonth", "Os dias por mês devem ficar entre 1 e 31.");

        AddIf(errors, request.HoursPerDay is < 0.5m or > 24m,
            "hoursPerDay", "As horas por dia devem ficar entre 0,5 e 24.");

        AddIf(errors, request.DiscountPercent is < 0 or > 100,
            "discountPercent", "O desconto deve ficar entre 0% e 100%.");

        AddIf(errors, request.EmployerChargesPercent is < 0 or > 100,
            "employerChargesPercent", "Os encargos devem ficar entre 0% e 100%.");

        return errors;
    }

    public static Dictionary<string, string[]> Validate(SaveSimulationRequest request)
    {
        Dictionary<string, string[]> errors = Validate(request.ToCalculationRequest());

        if (!string.IsNullOrWhiteSpace(request.Label) && request.Label.Trim().Length > 120)
        {
            errors["label"] = ["O nome da simulação deve ter no máximo 120 caracteres."];
        }

        AddIf(errors, request.ItemPrice is < 0 or > MaxMoney,
            "itemPrice", "O preço do item deve ficar entre R$ 0,00 e R$ 1 bilhão.");

        return errors;
    }

    private static void AddIf(
        IDictionary<string, string[]> errors,
        bool condition,
        string field,
        string message)
    {
        if (condition)
        {
            errors[field] = [message];
        }
    }
}
