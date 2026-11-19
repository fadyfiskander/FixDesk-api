using FixDesk.Application.Devices.Contracts;
using FixDesk.Application.Devices.Dtos;
using MediatR;

namespace FixDesk.Application.Devices.Queries
{
    // The devices list shown inside a customer screen.
    public record GetCustomerDevicesQuery(Guid CustomerId) : IRequest<IReadOnlyList<DeviceSummaryDto>>;

    public class GetCustomerDevicesQueryHandler(IDeviceQueryRepository devices)
        : IRequestHandler<GetCustomerDevicesQuery, IReadOnlyList<DeviceSummaryDto>>
    {
        public Task<IReadOnlyList<DeviceSummaryDto>> Handle(GetCustomerDevicesQuery request, CancellationToken cancellationToken) =>
            devices.GetAllByCustomerIdAsync(request.CustomerId, cancellationToken);
    }
}
