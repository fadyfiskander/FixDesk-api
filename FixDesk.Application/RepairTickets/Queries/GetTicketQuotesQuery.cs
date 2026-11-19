using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using MediatR;

namespace FixDesk.Application.RepairTickets.Queries
{
    // Quote version history of a ticket, oldest first.
    public record GetTicketQuotesQuery(Guid TicketId) : IRequest<IReadOnlyList<TicketQuoteDto>>;

    public class GetTicketQuotesQueryHandler(ITicketQuoteQueryRepository quotes)
        : IRequestHandler<GetTicketQuotesQuery, IReadOnlyList<TicketQuoteDto>>
    {
        public Task<IReadOnlyList<TicketQuoteDto>> Handle(GetTicketQuotesQuery request, CancellationToken cancellationToken) =>
            quotes.GetAllByTicketIdAsync(request.TicketId, cancellationToken);
    }
}
