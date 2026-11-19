using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using MediatR;

namespace FixDesk.Application.RepairTickets.Queries
{
    public record GetTicketStatusHistoryQuery(Guid TicketId) : IRequest<IReadOnlyList<TicketStatusHistoryDto>>;

    public class GetTicketStatusHistoryQueryHandler(ITicketStatusHistoryQueryRepository history)
        : IRequestHandler<GetTicketStatusHistoryQuery, IReadOnlyList<TicketStatusHistoryDto>>
    {
        public Task<IReadOnlyList<TicketStatusHistoryDto>> Handle(GetTicketStatusHistoryQuery request, CancellationToken cancellationToken) =>
            history.GetAllByTicketIdAsync(request.TicketId, cancellationToken);
    }
}
