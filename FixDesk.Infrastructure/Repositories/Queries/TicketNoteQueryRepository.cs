using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class TicketNoteQueryRepository : QueryRepository, ITicketNoteQueryRepository
    {
        private const string NoteColumns =
            "Id, RepairTicketId, Content, CreatedByUserId, CreatedAtUtc";

        public TicketNoteQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<TicketNoteDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {NoteColumns}
                FROM {TableTicketNotes}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<TicketNoteDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<TicketNoteDto>> GetAllByTicketIdAsync(
            Guid repairTicketId, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {NoteColumns}
                FROM {TableTicketNotes}
                WHERE RepairTicketId = @RepairTicketId
                ORDER BY CreatedAtUtc, Id
                """;

            var rows = await Connection.QueryAsync<TicketNoteDto>(
                new CommandDefinition(
                    sql,
                    new { RepairTicketId = repairTicketId },
                    cancellationToken: cancellationToken));
            return rows.ToList();
        }
    }
}
