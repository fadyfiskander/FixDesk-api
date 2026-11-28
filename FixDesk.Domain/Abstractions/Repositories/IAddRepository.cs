namespace FixDesk.Domain.Abstractions.Repositories
{
    // Granular write contract: only aggregates that allow adding expose it.
    public interface IAddRepository<in TEntity>
    {
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    }
}
