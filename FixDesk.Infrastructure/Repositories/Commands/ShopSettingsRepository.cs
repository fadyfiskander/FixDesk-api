using FixDesk.Domain.Settings;
using FixDesk.Domain.Settings.Repositories;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class ShopSettingsRepository : WriteRepository<ShopSettings>, IShopSettingsRepository
    {
        public ShopSettingsRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<ShopSettings?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await Set.FindAsync([id], cancellationToken);
    }
}
