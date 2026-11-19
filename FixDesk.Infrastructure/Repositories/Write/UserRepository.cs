using FixDesk.Domain.Identity;
using FixDesk.Domain.Identity.Repositories;
using FixDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FixDesk.Infrastructure.Repositories.Write
{
    public class UserRepository : EfRepository<User, UserId>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
            _context.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken)!;

        public override Task DeleteAsync(User entity, CancellationToken cancellationToken = default)
        {
            entity.Deactivate();
            _context.Set<User>().Update(entity);
            return Task.CompletedTask;
        }
    }
}
