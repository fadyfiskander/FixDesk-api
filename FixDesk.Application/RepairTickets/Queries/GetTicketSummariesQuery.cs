using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using MediatR;

namespace FixDesk.Application.RepairTickets.Queries
{
    // The board/list view (latest first).
    public record GetTicketSummariesQuery : IRequest<IReadOnlyList<RepairTicketSummaryDto>>;

    public class GetTicketSummariesQueryHandler(IRepairTicketQueryRepository tickets)
        : IRequestHandler<GetTicketSummariesQuery, IReadOnlyList<RepairTicketSummaryDto>>
    {
        public Task<IReadOnlyList<RepairTicketSummaryDto>> Handle(GetTicketSummariesQuery request, CancellationToken cancellationToken) =>
            tickets.GetAllAsync(cancellationToken);
    }
}
