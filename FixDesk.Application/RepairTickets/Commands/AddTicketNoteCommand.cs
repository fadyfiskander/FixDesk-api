using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Notes are add-only (audit trail): no edit, no delete.
    public record AddTicketNoteCommand(
        Guid TicketId,
        string Content,
        Guid ByUserId) : ICommand<Guid>;

    public class AddTicketNoteCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<AddTicketNoteCommand, Guid>
    {
        public async Task<Guid> Handle(AddTicketNoteCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.AddNote(request.Content, request.ByUserId, DateTime.UtcNow);

            await tickets.UpdateAsync(ticket, cancellationToken);
            return ticket.Notes.Last().Id;
        }
    }
}
