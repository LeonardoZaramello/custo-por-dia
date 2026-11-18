using Dapper;
using MySqlConnector;

namespace CustoPorDia.Api.Data;

public sealed class DatabaseInitializer(
    MySqlDataSource dataSource,
    ILogger<DatabaseInitializer> logger) : IHostedService
{
    private const string TablesCheckSql = """
        SELECT COUNT(*)
        FROM `information_schema`.`TABLES`
        WHERE `TABLE_SCHEMA` = DATABASE()
          AND `TABLE_NAME` IN ('users', 'simulations');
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

            int tableCount = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                TablesCheckSql,
                cancellationToken: cancellationToken));

            if (tableCount < 2)
            {
                logger.LogError(
                    "Tabelas 'users' e/ou 'simulations' não encontradas. Execute database/schema.sql como root antes de iniciar a API.");
                return;
            }

            int hasUserIdColumn = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                UserIdColumnCheckSql,
                cancellationToken: cancellationToken));

            if (hasUserIdColumn == 0)
            {
                try
                {
                    await connection.ExecuteAsync(new CommandDefinition(
                        AddUserIdColumnSql,
                        cancellationToken: cancellationToken));

                    await connection.ExecuteAsync(new CommandDefinition(
                        AddUserIdIndexSql,
                        cancellationToken: cancellationToken));
                }
                catch (MySqlException exception)
                {
                    logger.LogError(
                        exception,
                        "A coluna 'user_id' está ausente. Execute database/migration-002-auth.sql como root.");
                    return;
                }

                logger.LogInformation(
                    "Coluna 'user_id' adicionada à tabela 'simulations' existente. Registros antigos ficarão sem usuário e não aparecerão no histórico.");
            }

            logger.LogInformation("Tabelas 'users' e 'simulations' prontas para uso.");
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Não foi possível verificar o MySQL. A API continuará no ar, mas autenticação e histórico ficarão indisponíveis.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
