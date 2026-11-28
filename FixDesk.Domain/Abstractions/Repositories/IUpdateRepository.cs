namespace FixDesk.Domain.Abstractions.Repositories
{
    // Granular write contract: only aggregates that allow updating expose it.
    public interface IUpdateRepository<in TEntity>
    {
        Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
    }
}
