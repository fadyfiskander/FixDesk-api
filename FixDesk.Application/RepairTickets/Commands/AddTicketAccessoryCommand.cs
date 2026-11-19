using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    public record AddTicketAccessoryCommand(Guid TicketId, string AccessoryName, string? Description = null) : ICommand;

    public class AddTicketAccessoryCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<AddTicketAccessoryCommand>
    {
        public async Task Handle(AddTicketAccessoryCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.AddAccessory(new DeviceAttachment(request.AccessoryName, request.Description ?? string.Empty));
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
