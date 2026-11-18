using Dapper;
using MySqlConnector;

namespace CustoPorDia.Api.Data;

public sealed class DatabaseInitializer(
    MySqlDataSource dataSource,
    ILogger<DatabaseInitializer> logger) : IHostedService
{
    private const string UsersTableSql = """
        CREATE TABLE IF NOT EXISTS `users` (
            `id` CHAR(36) NOT NULL,
            `name` VARCHAR(120) NOT NULL,
            `email` VARCHAR(255) NOT NULL,
            `password_hash` VARCHAR(255) NOT NULL,
            `created_at_utc` DATETIME(6) NOT NULL,
            PRIMARY KEY (`id`),
            UNIQUE KEY `ux_users_email` (`email`)
        ) ENGINE=InnoDB
          DEFAULT CHARSET=utf8mb4
          COLLATE=utf8mb4_unicode_ci;
        """;

    private const string SimulationsTableSql = """
        CREATE TABLE IF NOT EXISTS `simulations` (
            `id` CHAR(36) NOT NULL,
            `user_id` CHAR(36) NOT NULL,
            `label` VARCHAR(120) NOT NULL,
            `gross_monthly_salary` DECIMAL(18,2) NOT NULL,
            `working_days_per_month` INT NOT NULL,
            `hours_per_day` DECIMAL(4,2) NOT NULL,
            `discount_percent` DECIMAL(5,2) NOT NULL,
            `employer_charges_percent` DECIMAL(5,2) NOT NULL,
            `item_price` DECIMAL(18,2) NULL,
            `created_at_utc` DATETIME(6) NOT NULL,
            PRIMARY KEY (`id`),
            KEY `ix_simulations_user_created` (`user_id`, `created_at_utc`),
            CONSTRAINT `fk_simulations_users`
                FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
        ) ENGINE=InnoDB
          DEFAULT CHARSET=utf8mb4
          COLLATE=utf8mb4_unicode_ci;
        """;

    private const string UserIdColumnCheckSql = """
        SELECT COUNT(*)
        FROM `information_schema`.`COLUMNS`
        WHERE `TABLE_SCHEMA` = DATABASE()
          AND `TABLE_NAME` = 'simulations'
          AND `COLUMN_NAME` = 'user_id';
        """;

    private const string AddUserIdColumnSql = """
        ALTER TABLE `simulations`
            ADD COLUMN `user_id` CHAR(36) NULL AFTER `id`;
        """;

    private const string AddUserIdIndexSql = """
        ALTER TABLE `simulations`
            ADD INDEX `ix_simulations_user_created` (`user_id`, `created_at_utc`);
        """;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

            await connection.ExecuteAsync(new CommandDefinition(
                UsersTableSql,
                cancellationToken: cancellationToken));

            await connection.ExecuteAsync(new CommandDefinition(
                SimulationsTableSql,
                cancellationToken: cancellationToken));

            int hasUserIdColumn = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                UserIdColumnCheckSql,
                cancellationToken: cancellationToken));

            if (hasUserIdColumn == 0)
            {
                await connection.ExecuteAsync(new CommandDefinition(
                    AddUserIdColumnSql,
                    cancellationToken: cancellationToken));

                await connection.ExecuteAsync(new CommandDefinition(
                    AddUserIdIndexSql,
                    cancellationToken: cancellationToken));

                logger.LogInformation(
                    "Coluna 'user_id' adicionada à tabela 'simulations' existente. Registros antigos ficarão sem usuário e não aparecerão no histórico.");
            }

            logger.LogInformation("Tabelas 'users' e 'simulations' prontas para uso.");
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Não foi possível preparar o MySQL. A API continuará no ar, mas autenticação e histórico ficarão indisponíveis.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
