using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    public record SetTicketReceptionConditionCommand(Guid TicketId, string PhysicalStatus, string DefectDescription) : ICommand;

    public class SetTicketReceptionConditionCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<SetTicketReceptionConditionCommand>
    {
        public async Task Handle(SetTicketReceptionConditionCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.UpdateReceptionCondition(request.PhysicalStatus, request.DefectDescription);
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
