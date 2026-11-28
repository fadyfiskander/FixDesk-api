using FixDesk.Application.Common.DTOs;

namespace FixDesk.Application.Common.Interfaces
{
    public interface ISettingsService
    {
        Task<ShopSettings> GetSettingsAsync(CancellationToken cancellationToken);
        Task UpdateSettingsAsync(ShopSettings settings, CancellationToken cancellationToken);
        Task<ShopSettings> CreateDefaultAsync();
    }
}
