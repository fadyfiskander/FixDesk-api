using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Abstractions;
using FixDesk.Domain.Payments;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using FixDesk.Domain.TicketQuotes;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;
using Microsoft.EntityFrameworkCore;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class RepairTicketRepository : WriteRepository<RepairTicket>, IRepairTicketRepository
    {
        public RepairTicketRepository(AppDbContext context, ICurrentUserContext currentUser)
            : base(context, currentUser)
        {
        }

        // Aggregate roots are loaded with their children: aggregate methods (quotes, payments,
        // notes, history) enforce their rules against the full graph.
        public Task<RepairTicket?> GetByIdAsync(RepairTicketId id, CancellationToken cancellationToken = default)
            => Set
                .Include(t => t.Quotes)
                .Include(t => t.Payments)
                .Include(t => t.Notes)
                .Include(t => t.StatusHistory)
                .SingleOrDefaultAsync(t => t.Id == id, cancellationToken);

        public override async Task UpdateAsync(RepairTicket entity, CancellationToken cancellationToken = default)
        {
            // Root-only state assignment: EntityEntry.State does not recurse into children.
            // Children are tracked explicitly below (Added only when they do not exist yet),
            // so a payment added through the aggregate is INSERTed while existing rows are left alone.
            Context.Entry(entity).State = EntityState.Modified;

            await TrackNewChildrenAsync<TicketQuote, TicketQuoteId>(entity.Quotes, cancellationToken);
            await TrackNewChildrenAsync<Payment, Guid>(entity.Payments, cancellationToken);
            await TrackNewChildrenAsync<TicketNote, Guid>(entity.Notes, cancellationToken);
            await TrackNewChildrenAsync<TicketStatusHistory, Guid>(entity.StatusHistory, cancellationToken);
        }

        private async Task TrackNewChildrenAsync<TChild, TChildKey>(
            IEnumerable<TChild> children,
            CancellationToken cancellationToken)
            where TChild : Entity<TChildKey>
        {
            // Snapshot: EF relationship fixup may mutate the aggregate's collection during Add.
            foreach (var child in children.ToArray())
            {
                if (Context.Entry(child).State != EntityState.Detached)
                    continue;

                var existsInDatabase = await Context.Set<TChild>()
                    .FindAsync([child.Id!], cancellationToken) is not null;

                if (!existsInDatabase)
                    Context.Add(child);
            }
        }
    }
}
