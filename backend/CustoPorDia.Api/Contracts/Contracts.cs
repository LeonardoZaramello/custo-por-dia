using CustoPorDia.Api.Data;
using CustoPorDia.Domain;

namespace CustoPorDia.Api.Contracts;

public sealed record CalculationRequest(
    decimal GrossMonthlySalary,
    int WorkingDaysPerMonth,
    decimal HoursPerDay,
    decimal DiscountPercent,
    decimal EmployerChargesPercent)
{
    public SalaryInputs ToInputs() => new(
        GrossMonthlySalary,
        WorkingDaysPerMonth,
        HoursPerDay,
        DiscountPercent,
        EmployerChargesPercent);
}

public sealed record SaveSimulationRequest(
    string? Label,
    decimal GrossMonthlySalary,
    int WorkingDaysPerMonth,
    decimal HoursPerDay,
    decimal DiscountPercent,
    decimal EmployerChargesPercent,
    decimal? ItemPrice)
{
    public CalculationRequest ToCalculationRequest() => new(
        GrossMonthlySalary,
        WorkingDaysPerMonth,
        HoursPerDay,
        DiscountPercent,
        EmployerChargesPercent);
}

public sealed record CalculationResponse(
    decimal DailyValue,
    decimal HourlyValue,
    decimal PerMinuteValue,
    decimal PerSecondValue,
    decimal WeeklyValue,
    int WeekDays,
    decimal NetMonthlySalary,
    decimal NetDailyValue,
    decimal NetHourlyValue,
    decimal NetPerMinuteValue,
    decimal EmployerMonthlyCost,
    decimal EmployerDailyCost)
{
    public static CalculationResponse From(SalaryBreakdown breakdown) => new(
        breakdown.DailyValue,
        breakdown.HourlyValue,
        breakdown.PerMinuteValue,
        breakdown.PerSecondValue,
        breakdown.WeeklyValue,
        breakdown.WeekDays,
        breakdown.NetMonthlySalary,
        breakdown.NetDailyValue,
        breakdown.NetHourlyValue,
        breakdown.NetPerMinuteValue,
        breakdown.EmployerMonthlyCost,
        breakdown.EmployerDailyCost);
}

public sealed record SimulationInputsResponse(
    decimal GrossMonthlySalary,
    int WorkingDaysPerMonth,
    decimal HoursPerDay,
    decimal DiscountPercent,
    decimal EmployerChargesPercent,
    decimal? ItemPrice);

public sealed record SimulationResponse(
    string Id,
    string Label,
    DateTime CreatedAtUtc,
    SimulationInputsResponse Inputs,
    CalculationResponse Result)
{
    public static SimulationResponse From(SimulationRecord record, SalaryBreakdown breakdown) => new(
        record.Id.ToString("D"),
        record.Label,
        DateTime.SpecifyKind(record.CreatedAtUtc, DateTimeKind.Utc),
        new SimulationInputsResponse(
            record.GrossMonthlySalary,
            record.WorkingDaysPerMonth,
            record.HoursPerDay,
            record.DiscountPercent,
            record.EmployerChargesPercent,
            record.ItemPrice),
        CalculationResponse.From(breakdown));
}
