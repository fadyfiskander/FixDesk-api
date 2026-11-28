using FixDesk.Domain.Abstractions.Repositories;

namespace FixDesk.Domain.Devices.Repositories
{
    // Write side (EF Core): add/update/remove (soft delete, IsDeleted).
    public interface IDeviceRepository :
        IAddRepository<Device>,
        IUpdateRepository<Device>,
        IRemoveRepository<Device>
    {
        Task<Device?> GetByIdAsync(DeviceId id, CancellationToken cancellationToken = default);
    }
}
