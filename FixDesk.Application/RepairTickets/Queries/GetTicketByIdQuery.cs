using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using MediatR;

namespace FixDesk.Application.RepairTickets.Queries
{
    // Full ticket card: root + computed money + all children (quotes, payments, notes, history).
    public record GetTicketByIdQuery(Guid Id) : IRequest<RepairTicketDto?>;

    public class GetTicketByIdQueryHandler(IRepairTicketQueryRepository tickets)
        : IRequestHandler<GetTicketByIdQuery, RepairTicketDto?>
    {
        public Task<RepairTicketDto?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken) =>
            tickets.GetByIdAsync(request.Id, cancellationToken);
    }
}
