using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class TicketQuoteQueryRepository : QueryRepository, ITicketQuoteQueryRepository
    {
        private const string QuoteColumns = """
            Id, RepairTicketId, VersionNumber, AmountInCents, Reason, Status,
            CreatedAtUtc, ActionAtUtc, ActionByUserId, RejectReason
            """;

        public TicketQuoteQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<TicketQuoteDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {QuoteColumns}
                FROM {TableTicketQuotes}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<TicketQuoteDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<TicketQuoteDto>> GetAllByTicketIdAsync(
            Guid repairTicketId, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {QuoteColumns}
                FROM {TableTicketQuotes}
                WHERE RepairTicketId = @RepairTicketId
                ORDER BY VersionNumber
                """;

            var rows = await Connection.QueryAsync<TicketQuoteDto>(
                new CommandDefinition(
                    sql,
                    new { RepairTicketId = repairTicketId },
                    cancellationToken: cancellationToken));
            return rows.ToList();
        }
    }
}
