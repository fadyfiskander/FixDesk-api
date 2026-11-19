using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Sets or clears (null) the promised delivery date.
    public record SetTicketExpectedDeliveryCommand(Guid TicketId, DateTime? ExpectedDeliveryAtUtc) : ICommand;

    public class SetTicketExpectedDeliveryCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<SetTicketExpectedDeliveryCommand>
    {
        public async Task Handle(SetTicketExpectedDeliveryCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.SetExpectedDelivery(request.ExpectedDeliveryAtUtc);
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
