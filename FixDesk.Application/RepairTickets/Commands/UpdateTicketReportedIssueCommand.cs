using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    public record UpdateTicketReportedIssueCommand(Guid TicketId, string ReportedIssue) : ICommand;

    public class UpdateTicketReportedIssueCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<UpdateTicketReportedIssueCommand>
    {
        public async Task Handle(UpdateTicketReportedIssueCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.UpdateReportedIssue(request.ReportedIssue);
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
