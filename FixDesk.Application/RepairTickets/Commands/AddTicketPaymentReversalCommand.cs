using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Corrects an existing payment by chaining a reversal entry onto it.
    public record AddTicketPaymentReversalCommand(
        Guid TicketId,
        Guid OriginalPaymentId,
        long AmountInCents,
        Guid ByUserId) : ICommand<Guid>;

    public class AddTicketPaymentReversalCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<AddTicketPaymentReversalCommand, Guid>
    {
        public async Task<Guid> Handle(AddTicketPaymentReversalCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            var payment = ticket.RecordPayment(
                request.AmountInCents,
                request.ByUserId,
                DateTime.UtcNow,
                Domain.Payments.PaymentType.Reversal,
                request.OriginalPaymentId);

            await tickets.UpdateAsync(ticket, cancellationToken);
            return payment.Id;
        }
    }
}
