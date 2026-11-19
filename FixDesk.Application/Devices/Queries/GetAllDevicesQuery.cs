using FixDesk.Application.Devices.Contracts;
using FixDesk.Application.Devices.Dtos;
using MediatR;

namespace FixDesk.Application.Devices.Queries
{
    public record GetAllDevicesQuery : IRequest<IReadOnlyList<DeviceDto>>;

    public class GetAllDevicesQueryHandler(IDeviceQueryRepository devices)
        : IRequestHandler<GetAllDevicesQuery, IReadOnlyList<DeviceDto>>
    {
        public Task<IReadOnlyList<DeviceDto>> Handle(GetAllDevicesQuery request, CancellationToken cancellationToken) =>
            devices.GetAllAsync(cancellationToken);
    }
}
