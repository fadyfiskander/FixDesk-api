using FixDesk.Application.Common.Interfaces;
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

        // Session access for the write side, mirroring QueryRepository: concrete repositories
        // pull whatever they need (user id, role, ...) from here instead of method parameters.
        protected readonly ICurrentUserContext CurrentUser;

        protected WriteRepository(AppDbContext context, ICurrentUserContext currentUser)
        {
            Context = context;
            CurrentUser = currentUser;
        }

        // Convenience for repositories that only need the identity, mirroring QueryRepository.
        public Guid UserId
        {
            get
            {
                var userId = CurrentUser.UserId;
                if (userId == Guid.Empty)
                    throw new ArgumentNullException(nameof(userId), "UserId is not valid.");

                return userId;
            }
        }

        public async virtual Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
            => await Set.AddAsync(entity, cancellationToken);

        public async virtual Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
            => Set.Update(entity);
        
        public async virtual Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default)
            => Set.Remove(entity);
    }
}