namespace FixDesk.Domain.Abstractions.Repositories
{
    // Granular write contract: only aggregates that allow removal expose it.
    // Removing an aggregate that is soft-deleted is handled by its implementation.
    public interface IRemoveRepository<in TEntity>
    {
        Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default);
    }
}
