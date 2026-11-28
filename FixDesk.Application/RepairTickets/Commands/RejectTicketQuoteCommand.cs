using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using FixDesk.Domain.TicketQuotes;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    public record RejectTicketQuoteCommand(Guid TicketId, Guid QuoteId, string? RejectReason = null) : ICommand;

    public class RejectTicketQuoteCommandHandler(IRepairTicketRepository tickets, ICurrentUserContext currentUser)
        : BaseCommand(currentUser), IRequestHandler<RejectTicketQuoteCommand>
    {
        public async Task Handle(RejectTicketQuoteCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.RejectQuote(
                new TicketQuoteId(request.QuoteId),
                request.RejectReason,
                UserId,
                DateTime.UtcNow);

            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
