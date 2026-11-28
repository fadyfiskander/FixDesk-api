using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Single entry point for every state change: the aggregate enforces the
    // state machine, the approved-quote rule and the outstanding-balance rule.
    // WarrantyDays matters only for Delivering; AllowOutstandingBalance is the
    // owner's explicit exception to deliver an unpaid ticket.
    // The actor is the authenticated user (UserId), never a request parameter.
    public record AdvanceTicketStateCommand(
        Guid TicketId,
        RepairTicketState TargetState,
        int? WarrantyDays = null,
        bool AllowOutstandingBalance = false) : ICommand;

    public class AdvanceTicketStateCommandHandler(IRepairTicketRepository tickets, ICurrentUserContext currentUser)
        : BaseCommand(currentUser), IRequestHandler<AdvanceTicketStateCommand>
    {
        public async Task Handle(AdvanceTicketStateCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.TransitionTo(
                request.TargetState,
                UserId,
                DateTime.UtcNow,
                request.WarrantyDays,
                request.AllowOutstandingBalance);

            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
