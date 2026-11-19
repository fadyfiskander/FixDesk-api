using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Sets or clears (null) the per-ticket inspection fee, whatever the shop default is.
    public record SetTicketInspectionFeeCommand(Guid TicketId, long? FeeInCents) : ICommand;

    public class SetTicketInspectionFeeCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<SetTicketInspectionFeeCommand>
    {
        public async Task Handle(SetTicketInspectionFeeCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.SetInspectionFee(request.FeeInCents);
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
