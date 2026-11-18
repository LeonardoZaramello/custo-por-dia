namespace CustoPorDia.Api.Data;

public interface ISimulationRepository
{
    Task AddAsync(SimulationRecord simulation, CancellationToken cancellationToken);

    Task<IReadOnlyList<SimulationRecord>> ListAsync(
        Guid userId,
        int limit,
        CancellationToken cancellationToken);

    Task<SimulationRecord?> GetByIdAsync(
        Guid userId,
        Guid id,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken);
}
