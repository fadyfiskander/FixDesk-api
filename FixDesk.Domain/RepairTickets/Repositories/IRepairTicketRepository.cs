using FixDesk.Domain.Abstractions.Repositories;

namespace FixDesk.Domain.RepairTickets.Repositories
{
    // Write side (EF Core): add/update the aggregate (the root plus its children).
    // There is no remove: a ticket is cancelled through its state machine.
    public interface IRepairTicketRepository :
        IAddRepository<RepairTicket>,
        IUpdateRepository<RepairTicket>
    {
        Task<RepairTicket?> GetByIdAsync(RepairTicketId id, CancellationToken cancellationToken = default);
    }
}
