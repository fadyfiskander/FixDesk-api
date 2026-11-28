using FixDesk.Domain.Abstractions.Repositories;
using FixDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FixDesk.Infrastructure.Repositories.Commands.Bases
{
    // Base of every EF Core write repository. Add / Update / Remove live here once and are
    // virtual so a concrete repository can override the behaviour (for example soft delete).
    // Saving is done by the command pipeline, never by a repository.
    public abstract class WriteRepository<TEntity> :
        IAddRepository<TEntity>,
        IUpdateRepository<TEntity>,
        IRemoveRepository<TEntity>
        where TEntity : class
    {
        protected readonly AppDbContext Context;
        protected DbSet<TEntity> Set => Context.Set<TEntity>();

        protected WriteRepository(AppDbContext context) => Context = context;

        public async virtual Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
            => await Set.AddAsync(entity, cancellationToken);

        public async virtual Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
            => Set.Update(entity);
        
        public async virtual Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default)
            => Set.Remove(entity);
    }
}