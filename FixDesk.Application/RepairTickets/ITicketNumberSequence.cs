using FixDesk.Application.Common.Abstractions;

namespace FixDesk.Application.RepairTickets
{
    // Global readable ticket number: MAX(TicketNumber) + 1 in the storage (Infrastructure).
    // Concurrency is serialized by the singleton SQLite file (single user MVP of the reference).
    public interface ITicketNumberSequence
    {
        Task<long> GetNextAsync(CancellationToken cancellationToken = default);
    }
}
