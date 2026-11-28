using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Brands;
using FixDesk.Domain.Brands.Repositories;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class BrandRepository : WriteRepository<Brand>, IBrandRepository
    {
        public BrandRepository(AppDbContext context, ICurrentUserContext currentUser)
            : base(context, currentUser)
        {
        }

        public async Task<Brand?> GetByIdAsync(BrandId id, CancellationToken cancellationToken = default)
            => await Set.FindAsync([id], cancellationToken);
    }
}
