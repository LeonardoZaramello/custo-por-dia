using CustoPorDia.Domain;
using Xunit;

namespace CustoPorDia.Tests;

public sealed class SalaryCalculatorTests
{
    [Fact]
    public void Calcula_os_valores_padrao_de_3500_em_22_dias_e_8_horas()
    {
        SalaryBreakdown result = SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 3500m,
            WorkingDaysPerMonth: 22,
            HoursPerDay: 8m,
            DiscountPercent: 0m,
            EmployerChargesPercent: 0m));

        Assert.Equal(159.090909m, result.DailyValue);
        Assert.Equal(19.886364m, result.HourlyValue);
        Assert.Equal(0.331439m, result.PerMinuteValue);
        Assert.Equal(0.005524m, result.PerSecondValue);
        Assert.Equal(5, result.WeekDays);
        Assert.Equal(795.454545m, result.WeeklyValue);
        Assert.Equal(3500m, result.NetMonthlySalary);
        Assert.Equal(159.090909m, result.NetDailyValue);
        Assert.Equal(159.090909m, result.EmployerDailyCost);
    }

    [Fact]
    public void Aplica_desconto_no_salario_e_encargos_da_empresa()
    {
        SalaryBreakdown result = SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 3500m,
            WorkingDaysPerMonth: 22,
            HoursPerDay: 8m,
            DiscountPercent: 10m,
            EmployerChargesPercent: 70m));

        Assert.Equal(3150m, result.NetMonthlySalary);
        Assert.Equal(143.181818m, result.NetDailyValue);
        Assert.Equal(17.897727m, result.NetHourlyValue);
        Assert.Equal(0.298295m, result.NetPerMinuteValue);
        Assert.Equal(5950m, result.EmployerMonthlyCost);
        Assert.Equal(270.454545m, result.EmployerDailyCost);
    }

    [Fact]
    public void Usa_sete_dias_na_semana_quando_a_base_e_de_30_dias()
    {
        SalaryBreakdown result = SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 3000m,
            WorkingDaysPerMonth: 30,
            HoursPerDay: 8m,
            DiscountPercent: 0m,
            EmployerChargesPercent: 0m));

        Assert.Equal(100m, result.DailyValue);
        Assert.Equal(12.5m, result.HourlyValue);
        Assert.Equal(7, result.WeekDays);
        Assert.Equal(700m, result.WeeklyValue);
    }

    [Fact]
    public void Salario_zero_gera_resultados_zerados()
    {
        SalaryBreakdown result = SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 0m,
            WorkingDaysPerMonth: 22,
            HoursPerDay: 8m,
            DiscountPercent: 0m,
            EmployerChargesPercent: 0m));

        Assert.Equal(0m, result.DailyValue);
        Assert.Equal(0m, result.HourlyValue);
        Assert.Equal(0m, result.PerMinuteValue);
        Assert.Equal(0m, result.PerSecondValue);
        Assert.Equal(0m, result.NetMonthlySalary);
        Assert.Equal(0m, result.EmployerDailyCost);
    }

    [Fact]
    public void Rejeita_dias_por_mes_fora_do_intervalo()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 3500m,
            WorkingDaysPerMonth: 0,
            HoursPerDay: 8m,
            DiscountPercent: 0m,
            EmployerChargesPercent: 0m)));

        Assert.Throws<ArgumentOutOfRangeException>(() => SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 3500m,
            WorkingDaysPerMonth: 32,
            HoursPerDay: 8m,
            DiscountPercent: 0m,
            EmployerChargesPercent: 0m)));
    }

    [Fact]
    public void Rejeita_horas_e_percentuais_invalidos()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 3500m,
            WorkingDaysPerMonth: 22,
            HoursPerDay: 0m,
            DiscountPercent: 0m,
            EmployerChargesPercent: 0m)));

        Assert.Throws<ArgumentOutOfRangeException>(() => SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 3500m,
            WorkingDaysPerMonth: 22,
            HoursPerDay: 8m,
            DiscountPercent: 101m,
            EmployerChargesPercent: 0m)));

        Assert.Throws<ArgumentOutOfRangeException>(() => SalaryCalculator.Calculate(new SalaryInputs(
            GrossMonthlySalary: 3500m,
            WorkingDaysPerMonth: 22,
            HoursPerDay: 8m,
            DiscountPercent: 0m,
            EmployerChargesPercent: -1m)));
    }
}
