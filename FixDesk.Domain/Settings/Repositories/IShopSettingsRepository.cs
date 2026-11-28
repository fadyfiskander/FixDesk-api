using FixDesk.Domain.Abstractions.Repositories;

namespace FixDesk.Domain.Settings.Repositories
{
    // Write side (EF Core): a single row (Id = ShopSettings.SingleRowId).
    // AddAsync inserts the row on first save; every later save updates it.
    public interface IShopSettingsRepository :
        IAddRepository<ShopSettings>,
        IUpdateRepository<ShopSettings>
    {
        Task<ShopSettings?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
