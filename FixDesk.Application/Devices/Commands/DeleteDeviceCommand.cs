using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Devices;
using FixDesk.Domain.Devices.Repositories;
using MediatR;

namespace FixDesk.Application.Devices.Commands
{
    // Soft delete: devices are never removed physically (reference rule).
    public record DeleteDeviceCommand(Guid Id) : ICommand;

    public class DeleteDeviceCommandHandler(IDeviceRepository devices)
        : IRequestHandler<DeleteDeviceCommand>
    {
        public async Task Handle(DeleteDeviceCommand request, CancellationToken cancellationToken)
        {
            var device = Ensure.Found(
                await devices.GetByIdAsync(new DeviceId(request.Id), cancellationToken), "Device");

            await devices.DeleteAsync(device, cancellationToken);
        }
    }
}
