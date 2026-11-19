using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Payments are immutable (reference rule section 10): a correction is a
    // separate reversal entry, never an update or delete.
    public record AddTicketPaymentCommand(
        Guid TicketId,
        long AmountInCents,
        Guid ByUserId) : ICommand<Guid>;

    public class AddTicketPaymentCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<AddTicketPaymentCommand, Guid>
    {
        public async Task<Guid> Handle(AddTicketPaymentCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            var payment = ticket.RecordPayment(request.AmountInCents, request.ByUserId, DateTime.UtcNow);

            await tickets.UpdateAsync(ticket, cancellationToken);
            return payment.Id;
        }
    }
}
