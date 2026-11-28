using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Identity;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Notes are add-only (audit trail): no edit, no delete.
    public record AddTicketNoteCommand(
        Guid TicketId,
        string Content) : ICommand<Guid>;

    public class AddTicketNoteCommandHandler(IRepairTicketRepository tickets, ICurrentUserContext currentUser)
        : IRequestHandler<AddTicketNoteCommand, Guid>
    {
        public async Task<Guid> Handle(AddTicketNoteCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            var userId = currentUser.UserId;
            if (userId == Guid.Empty)
                throw new ArgumentNullException(nameof(userId), "UserId cannot be null");

            ticket.AddNote(request.Content, userId, DateTime.UtcNow);

            await tickets.UpdateAsync(ticket, cancellationToken);
            return ticket.Notes.Last().Id;
        }
    }
}
