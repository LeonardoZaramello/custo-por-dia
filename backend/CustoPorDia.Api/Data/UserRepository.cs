using Dapper;
using MySqlConnector;

namespace CustoPorDia.Api.Data;

public sealed class UserRepository(MySqlDataSource dataSource) : IUserRepository
{
    private const string InsertSql = """
        INSERT INTO `users`
            (`id`, `name`, `email`, `password_hash`, `created_at_utc`)
        VALUES
            (@Id, @Name, @Email, @PasswordHash, @CreatedAtUtc);
        """;

    private const string SelectSql = """
        SELECT
            `id` AS Id,
            `name` AS Name,
            `email` AS Email,
            `password_hash` AS PasswordHash,
            `created_at_utc` AS CreatedAtUtc
        FROM `users`
        """;

    public async Task<UserRecord?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<UserRecord>(new CommandDefinition(
            $"{SelectSql} WHERE `email` = @Email LIMIT 1;",
            new { Email = email },
            cancellationToken: cancellationToken));
    }

    public async Task<UserRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<UserRecord>(new CommandDefinition(
            $"{SelectSql} WHERE `id` = @Id LIMIT 1;",
            new { Id = id },
            cancellationToken: cancellationToken));
    }

    public async Task CreateAsync(UserRecord user, CancellationToken cancellationToken)
    {
        await using MySqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition(
            InsertSql,
            user,
            cancellationToken: cancellationToken));
    }
}
