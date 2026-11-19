using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Brands;
using FixDesk.Domain.Categories;
using FixDesk.Domain.Customers;
using FixDesk.Domain.Devices;
using FixDesk.Domain.Devices.Repositories;
using MediatR;

namespace FixDesk.Application.Devices.Commands
{
    public record UpdateDeviceCommand(
        Guid Id,
        string Model,
        Guid BrandId,
        Guid CategoryId,
        Guid CustomerId,
        string? SerialNumber = null) : ICommand;

    public class UpdateDeviceCommandHandler(IDeviceRepository devices)
        : IRequestHandler<UpdateDeviceCommand>
    {
        public async Task Handle(UpdateDeviceCommand request, CancellationToken cancellationToken)
        {
            var device = Ensure.Found(
                await devices.GetByIdAsync(new DeviceId(request.Id), cancellationToken), "Device");

            device.Update(
                request.Model,
                new BrandId(request.BrandId),
                new CategoryId(request.CategoryId),
                new CustomerId(request.CustomerId),
                request.SerialNumber);

            await devices.UpdateAsync(device, cancellationToken);
        }
    }
}
