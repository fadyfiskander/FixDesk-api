using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Devices;
using FixDesk.Domain.Devices.Repositories;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class DeviceRepository : WriteRepository<Device>, IDeviceRepository
    {
        public DeviceRepository(AppDbContext context, ICurrentUserContext currentUser)
            : base(context, currentUser)
        {
        }

        public async Task<Device?> GetByIdAsync(DeviceId id, CancellationToken cancellationToken = default)
            => await Set.FindAsync([id], cancellationToken);

        // Devices are never removed physically (reference rule).
        public async override Task RemoveAsync(Device entity, CancellationToken cancellationToken = default)
        {
            entity.SoftDelete();
            Set.Update(entity);
        }
    }
}
