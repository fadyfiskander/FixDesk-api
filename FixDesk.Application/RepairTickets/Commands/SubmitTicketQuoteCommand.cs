using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // New quote version: previous pending/approved versions become Superseded automatically.
    // The author is the authenticated user (UserId), never a request parameter.
    public record SubmitTicketQuoteCommand(
        Guid TicketId,
        long AmountInCents,
        string Reason) : ICommand<Guid>;

    public class SubmitTicketQuoteCommandHandler(IRepairTicketRepository tickets, ICurrentUserContext currentUser)
        : BaseCommand(currentUser), IRequestHandler<SubmitTicketQuoteCommand, Guid>
    {
        public async Task<Guid> Handle(SubmitTicketQuoteCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            var quote = ticket.SubmitQuote(
                request.AmountInCents,
                request.Reason,
                UserId,
                DateTime.UtcNow);

            await tickets.UpdateAsync(ticket, cancellationToken);
            return quote.Id.Value;
        }
    }
}
