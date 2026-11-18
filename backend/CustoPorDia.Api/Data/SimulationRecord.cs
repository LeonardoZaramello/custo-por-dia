using CustoPorDia.Domain;

namespace CustoPorDia.Api.Data;

public sealed class SimulationRecord
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Label { get; set; } = string.Empty;

    public decimal GrossMonthlySalary { get; set; }

    public int WorkingDaysPerMonth { get; set; }

    public decimal HoursPerDay { get; set; }

    public decimal DiscountPercent { get; set; }

    public decimal EmployerChargesPercent { get; set; }

    public decimal? ItemPrice { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public SalaryInputs ToInputs() => new(
        GrossMonthlySalary,
        WorkingDaysPerMonth,
        HoursPerDay,
        DiscountPercent,
        EmployerChargesPercent);
}
