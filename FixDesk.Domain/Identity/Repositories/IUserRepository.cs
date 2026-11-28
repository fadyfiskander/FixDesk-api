using FixDesk.Domain.Abstractions.Repositories;

namespace FixDesk.Domain.Identity.Repositories
{
    // Write side (EF Core): add/update. Users are never removed; they switch off via Deactivate.
    public interface IUserRepository :
        IAddRepository<User>,
        IUpdateRepository<User>
    {
        Task<User?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default);

        // Login lookup: the only flow that needs the stored hash (never exposed further).
        Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    }
}
