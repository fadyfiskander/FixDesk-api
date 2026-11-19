using FixDesk.Application.RepairTickets;
using FixDesk.Domain.RepairTickets;
using Microsoft.EntityFrameworkCore;

namespace FixDesk.Infrastructure.Persistence
{
    // MAX(TicketNumber) + 1. SQLite's single-file usage (one shop, few stations)
    // makes this safe for the offline MVP scope of the reference.
    public class TicketNumberSequence(AppDbContext context) : ITicketNumberSequence
    {
        public async Task<long> GetNextAsync(CancellationToken cancellationToken = default)
        {
            var max = await context.Set<RepairTicket>().MaxAsync(t => (long?)t.TicketNumber, cancellationToken);
            return (max ?? 0) + 1;
        }
    }
}
