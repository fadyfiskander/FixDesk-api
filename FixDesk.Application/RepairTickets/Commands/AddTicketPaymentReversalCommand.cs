using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Corrects an existing payment by chaining a reversal entry onto it.
    // The recorder is the authenticated user (UserId), never a request parameter.
    public record AddTicketPaymentReversalCommand(
        Guid TicketId,
        Guid OriginalPaymentId,
        long AmountInCents) : ICommand<Guid>;

    public class AddTicketPaymentReversalCommandHandler(IRepairTicketRepository tickets, ICurrentUserContext currentUser)
        : BaseCommand(currentUser), IRequestHandler<AddTicketPaymentReversalCommand, Guid>
    {
        public async Task<Guid> Handle(AddTicketPaymentReversalCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            var payment = ticket.RecordPayment(
                request.AmountInCents,
                UserId,
                DateTime.UtcNow,
                Domain.Payments.PaymentType.Reversal,
                request.OriginalPaymentId);

            await tickets.UpdateAsync(ticket, cancellationToken);
            return payment.Id;
        }
    }
}
