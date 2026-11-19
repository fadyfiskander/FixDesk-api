using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using MediatR;

namespace FixDesk.Application.RepairTickets.Queries
{
    // The FD-000123 readable number shown everywhere on the screens.
    public record GetTicketByNumberQuery(long TicketNumber) : IRequest<RepairTicketDto?>;

    public class GetTicketByNumberQueryHandler(IRepairTicketQueryRepository tickets)
        : IRequestHandler<GetTicketByNumberQuery, RepairTicketDto?>
    {
        public Task<RepairTicketDto?> Handle(GetTicketByNumberQuery request, CancellationToken cancellationToken) =>
            tickets.GetByTicketNumberAsync(request.TicketNumber, cancellationToken);
    }
}
