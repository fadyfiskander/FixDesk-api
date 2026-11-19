using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Devices;
using FixDesk.Domain.Devices.Repositories;
using MediatR;

namespace FixDesk.Application.Devices.Commands
{
    public record RestoreDeviceCommand(Guid Id) : ICommand;

    public class RestoreDeviceCommandHandler(IDeviceRepository devices)
        : IRequestHandler<RestoreDeviceCommand>
    {
        public async Task Handle(RestoreDeviceCommand request, CancellationToken cancellationToken)
        {
            var device = Ensure.Found(
                await devices.GetByIdAsync(new DeviceId(request.Id), cancellationToken), "Device");

            device.Restore();
            await devices.UpdateAsync(device, cancellationToken);
        }
    }
}
