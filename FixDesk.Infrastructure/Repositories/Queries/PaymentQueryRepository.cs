using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class PaymentQueryRepository : QueryRepository, IPaymentQueryRepository
    {
        private const string PaymentColumns =
            "Id, RepairTicketId, Type, AmountInCents, OriginalPaymentId, CreatedByUserId, CreatedAtUtc";

        public PaymentQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<PaymentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {PaymentColumns}
                FROM {TablePayments}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<PaymentDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<PaymentDto>> GetAllByTicketIdAsync(
            Guid repairTicketId, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {PaymentColumns}
                FROM {TablePayments}
                WHERE RepairTicketId = @RepairTicketId
                ORDER BY CreatedAtUtc, Id
                """;

            var rows = await Connection.QueryAsync<PaymentDto>(
                new CommandDefinition(
                    sql,
                    new { RepairTicketId = repairTicketId },
                    cancellationToken: cancellationToken));
            return rows.ToList();
        }
    }
}
