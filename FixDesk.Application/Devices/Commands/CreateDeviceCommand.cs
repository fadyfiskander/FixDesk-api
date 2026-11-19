using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Brands;
using FixDesk.Domain.Categories;
using FixDesk.Domain.Customers;
using FixDesk.Domain.Devices;
using FixDesk.Domain.Devices.Repositories;
using MediatR;

namespace FixDesk.Application.Devices.Commands
{
    public record CreateDeviceCommand(
        string Model,
        Guid BrandId,
        Guid CategoryId,
        Guid CustomerId,
        string? SerialNumber = null) : ICommand<Guid>;

    public class CreateDeviceCommandHandler(IDeviceRepository devices)
        : IRequestHandler<CreateDeviceCommand, Guid>
    {
        public async Task<Guid> Handle(CreateDeviceCommand request, CancellationToken cancellationToken)
        {
            var device = Device.Create(
                request.Model,
                new BrandId(request.BrandId),
                new CategoryId(request.CategoryId),
                new CustomerId(request.CustomerId),
                request.SerialNumber);

            await devices.AddAsync(device, cancellationToken);
            return device.Id.Value;
        }
    }
}
