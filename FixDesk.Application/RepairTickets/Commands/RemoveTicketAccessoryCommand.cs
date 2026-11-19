using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    public record RemoveTicketAccessoryCommand(Guid TicketId, string AccessoryName) : ICommand;

    public class RemoveTicketAccessoryCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<RemoveTicketAccessoryCommand>
    {
        public async Task Handle(RemoveTicketAccessoryCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.RemoveAccessory(request.AccessoryName);
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
