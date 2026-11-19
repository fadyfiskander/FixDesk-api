using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using MediatR;

namespace FixDesk.Application.RepairTickets.Queries
{
    // The tickets list shown inside a customer screen.
    public record GetCustomerTicketsQuery(Guid CustomerId) : IRequest<IReadOnlyList<RepairTicketSummaryDto>>;

    public class GetCustomerTicketsQueryHandler(IRepairTicketQueryRepository tickets)
        : IRequestHandler<GetCustomerTicketsQuery, IReadOnlyList<RepairTicketSummaryDto>>
    {
        public Task<IReadOnlyList<RepairTicketSummaryDto>> Handle(GetCustomerTicketsQuery request, CancellationToken cancellationToken) =>
            tickets.GetAllByCustomerIdAsync(request.CustomerId, cancellationToken);
    }
}
