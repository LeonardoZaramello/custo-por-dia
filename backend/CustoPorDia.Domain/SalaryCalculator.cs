namespace CustoPorDia.Domain;

public sealed record SalaryInputs(
    decimal GrossMonthlySalary,
    int WorkingDaysPerMonth,
    decimal HoursPerDay,
    decimal DiscountPercent,
    decimal EmployerChargesPercent);

public sealed record SalaryBreakdown(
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
    decimal EmployerDailyCost);

public static class SalaryCalculator
{
    private const decimal PercentDivisor = 100m;
    private const int RateDecimals = 6;

    public static SalaryBreakdown Calculate(SalaryInputs input)
    {
        if (input.GrossMonthlySalary < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "O salário não pode ser negativo.");
        }

        if (input.WorkingDaysPerMonth is < 1 or > 31)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Os dias por mês devem ficar entre 1 e 31.");
        }

        if (input.HoursPerDay is <= 0 or > 24)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "As horas por dia devem ficar entre 0,5 e 24.");
        }

        if (input.DiscountPercent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "O desconto deve ficar entre 0% e 100%.");
        }

        if (input.EmployerChargesPercent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Os encargos devem ficar entre 0% e 100%.");
        }

        int days = input.WorkingDaysPerMonth;
        decimal hours = input.HoursPerDay;

        decimal daily = input.GrossMonthlySalary / days;
        decimal hourly = daily / hours;
        decimal perMinute = hourly / 60m;
        decimal perSecond = perMinute / 60m;

        int weekDays = Math.Max(1, (int)Math.Round(days * 7m / 30m, MidpointRounding.AwayFromZero));
        decimal weekly = daily * weekDays;

        decimal netMonthly = input.GrossMonthlySalary * (1m - input.DiscountPercent / PercentDivisor);
        decimal netDaily = netMonthly / days;
        decimal netHourly = netDaily / hours;
        decimal netPerMinute = netHourly / 60m;

        decimal employerMonthly = input.GrossMonthlySalary * (1m + input.EmployerChargesPercent / PercentDivisor);
        decimal employerDaily = employerMonthly / days;

        return new SalaryBreakdown(
            Round(daily),
            Round(hourly),
            Round(perMinute),
            Round(perSecond),
            Round(weekly),
            weekDays,
            Round(netMonthly),
            Round(netDaily),
            Round(netHourly),
            Round(netPerMinute),
            Round(employerMonthly),
            Round(employerDaily));
    }

    private static decimal Round(decimal value) =>
        Math.Round(value, RateDecimals, MidpointRounding.AwayFromZero);
}
