using FixDesk.Application.Devices.Contracts;
using FixDesk.Application.Devices.Dtos;
using MediatR;

namespace FixDesk.Application.Devices.Queries
{
    public record GetDeviceByIdQuery(Guid Id) : IRequest<DeviceDto?>;

    public class GetDeviceByIdQueryHandler(IDeviceQueryRepository devices)
        : IRequestHandler<GetDeviceByIdQuery, DeviceDto?>
    {
        public Task<DeviceDto?> Handle(GetDeviceByIdQuery request, CancellationToken cancellationToken) =>
            devices.GetByIdAsync(request.Id, cancellationToken);
    }
}
