using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using MediatR;

namespace FixDesk.Application.RepairTickets.Queries
{
    public record GetTicketNotesQuery(Guid TicketId) : IRequest<IReadOnlyList<TicketNoteDto>>;

    public class GetTicketNotesQueryHandler(ITicketNoteQueryRepository notes)
        : IRequestHandler<GetTicketNotesQuery, IReadOnlyList<TicketNoteDto>>
    {
        public Task<IReadOnlyList<TicketNoteDto>> Handle(GetTicketNotesQuery request, CancellationToken cancellationToken) =>
            notes.GetAllByTicketIdAsync(request.TicketId, cancellationToken);
    }
}
