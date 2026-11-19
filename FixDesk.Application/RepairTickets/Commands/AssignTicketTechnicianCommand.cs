using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Assigns or clears (null) the technician user on the ticket.
    // No FK constraint: AssignedTechnicianId is a plain optional Guid.
    public record AssignTicketTechnicianCommand(Guid TicketId, Guid? TechnicianUserId) : ICommand;

    public class AssignTicketTechnicianCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<AssignTicketTechnicianCommand>
    {
        public async Task Handle(AssignTicketTechnicianCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.AssignTechnician(request.TechnicianUserId);
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
