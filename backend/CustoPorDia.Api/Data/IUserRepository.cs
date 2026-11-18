namespace CustoPorDia.Api.Data;

public interface IUserRepository
{
    Task<UserRecord?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<UserRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task CreateAsync(UserRecord user, CancellationToken cancellationToken);
}
