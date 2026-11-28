using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class TicketStatusHistoryQueryRepository : QueryRepository, ITicketStatusHistoryQueryRepository
    {
        private const string HistoryColumns =
            "Id, RepairTicketId, FromState, ToState, ChangedByUserId, ChangedAtUtc";

        public TicketStatusHistoryQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<TicketStatusHistoryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {HistoryColumns}
                FROM {TableTicketStatusHistory}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<TicketStatusHistoryDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<TicketStatusHistoryDto>> GetAllByTicketIdAsync(
            Guid repairTicketId, CancellationToken cancellationToken = default)
        {
            // Audit ordering: time first; equal timestamps follow the state progression
            // (the enum numbers are ordered as the lifecycle advances).
            var sql = $"""
                SELECT {HistoryColumns}
                FROM {TableTicketStatusHistory}
                WHERE RepairTicketId = @RepairTicketId
                ORDER BY ChangedAtUtc, ToState, Id
                """;

            var rows = await Connection.QueryAsync<TicketStatusHistoryDto>(
                new CommandDefinition(
                    sql,
                    new { RepairTicketId = repairTicketId },
                    cancellationToken: cancellationToken));
            return rows.ToList();
        }
    }
}
