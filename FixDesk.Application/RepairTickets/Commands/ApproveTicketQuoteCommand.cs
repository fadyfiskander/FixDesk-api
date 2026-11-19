using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using FixDesk.Domain.TicketQuotes;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    public record ApproveTicketQuoteCommand(Guid TicketId, Guid QuoteId, Guid ByUserId) : ICommand;

    public class ApproveTicketQuoteCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<ApproveTicketQuoteCommand>
    {
        public async Task Handle(ApproveTicketQuoteCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.ApproveQuote(new TicketQuoteId(request.QuoteId), request.ByUserId, DateTime.UtcNow);

            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
