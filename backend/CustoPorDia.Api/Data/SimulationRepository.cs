using Dapper;
using MySqlConnector;

namespace CustoPorDia.Api.Data;

public sealed class SimulationRepository(MySqlDataSource dataSource) : ISimulationRepository
{
    private const string InsertSql = """
        INSERT INTO `simulations`
            (`id`, `user_id`, `label`, `gross_monthly_salary`, `working_days_per_month`,
             `hours_per_day`, `discount_percent`, `employer_charges_percent`,
             `item_price`, `created_at_utc`)
        VALUES
            (@Id, @UserId, @Label, @GrossMonthlySalary, @WorkingDaysPerMonth,
             @HoursPerDay, @DiscountPercent, @EmployerChargesPercent,
             @ItemPrice, @CreatedAtUtc);
        """;

    private const string SelectSql = """
        SELECT
            `id` AS Id,
            `user_id` AS UserId,
            `label` AS Label,
            `gross_monthly_salary` AS GrossMonthlySalary,
            `working_days_per_month` AS WorkingDaysPerMonth,
            `hours_per_day` AS HoursPerDay,
            `discount_percent` AS DiscountPercent,
            `employer_charges_percent` AS EmployerChargesPercent,
            `item_price` AS ItemPrice,
            `created_at_utc` AS CreatedAtUtc
        FROM `simulations`
        """;

    public async Task AddAsync(SimulationRecord simulation, CancellationToken cancellationToken)
    {
        await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition(
            InsertSql,
            simulation,
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<SimulationRecord>> ListAsync(
        Guid userId,
        int limit,
        CancellationToken cancellationToken)
    {
        await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        IEnumerable<SimulationRecord> rows = await connection.QueryAsync<SimulationRecord>(new CommandDefinition(
            $"{SelectSql} WHERE `user_id` = @UserId ORDER BY `created_at_utc` DESC LIMIT @Limit;",
            new { UserId = userId, Limit = limit },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<SimulationRecord?> GetByIdAsync(
        Guid userId,
        Guid id,
        CancellationToken cancellationToken)
    {
        await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<SimulationRecord>(new CommandDefinition(
            $"{SelectSql} WHERE `user_id` = @UserId AND `id` = @Id LIMIT 1;",
            new { UserId = userId, Id = id },
            cancellationToken: cancellationToken));
    }

    public async Task<bool> DeleteAsync(
        Guid userId,
        Guid id,
        CancellationToken cancellationToken)
    {
        await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        int affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM `simulations` WHERE `user_id` = @UserId AND `id` = @Id;",
            new { UserId = userId, Id = id },
            cancellationToken: cancellationToken));

        return affected > 0;
    }
}
