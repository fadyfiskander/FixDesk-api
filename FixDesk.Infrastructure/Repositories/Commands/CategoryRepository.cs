using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Categories;
using FixDesk.Domain.Categories.Repositories;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class CategoryRepository : WriteRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context, ICurrentUserContext currentUser)
            : base(context, currentUser)
        {
        }

        public async Task<Category?> GetByIdAsync(CategoryId id, CancellationToken cancellationToken = default)
            => await Set.FindAsync([id], cancellationToken);
    }
}
