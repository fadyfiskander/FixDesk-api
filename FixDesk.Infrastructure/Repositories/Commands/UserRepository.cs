using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Identity;
using FixDesk.Domain.Identity.Repositories;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;
using Microsoft.EntityFrameworkCore;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class UserRepository : WriteRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context, ICurrentUserContext currentUser)
            : base(context, currentUser)
        {
        }

        public async Task<User?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default)
            => await Set.FindAsync([id], cancellationToken);

        public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
            => Set.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }
}
