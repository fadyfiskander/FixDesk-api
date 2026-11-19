namespace FixDesk.Application.Common.Abstractions
{
    // Persistence boundary for the Application layer (implemented by EF Core in Infrastructure).
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);

        int SaveChanges();

        void BeginTransaction();

        Task BeginTransactionAsync(
            CancellationToken cancellationToken = default);

        void CommitTransaction();

        Task CommitTransactionAsync(
            CancellationToken cancellationToken = default);

        void RollbackTransaction();

        Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default);
    }
}
