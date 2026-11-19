using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    public record UpdateTicketDiagnosisCommand(Guid TicketId, string Diagnosis) : ICommand;

    public class UpdateTicketDiagnosisCommandHandler(IRepairTicketRepository tickets)
        : IRequestHandler<UpdateTicketDiagnosisCommand>
    {
        public async Task Handle(UpdateTicketDiagnosisCommand request, CancellationToken cancellationToken)
        {
            var ticket = Ensure.Found(
                await tickets.GetByIdAsync(new RepairTicketId(request.TicketId), cancellationToken), "Repair ticket");

            ticket.UpdateDiagnosis(request.Diagnosis);
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
