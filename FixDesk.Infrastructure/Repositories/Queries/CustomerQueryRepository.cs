using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.Customers.Contracts;
using FixDesk.Application.Customers.Dtos;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class CustomerQueryRepository : QueryRepository, ICustomerQueryRepository
    {
        private const string CustomerColumns =
            "Id, Name, PhoneNumber, SecondaryPhoneNumber, Email, Address, Notes, IsDeleted";

        private const string CustomerSummaryColumns =
            "Id, Name, PhoneNumber, SecondaryPhoneNumber, Email, Notes";

        public CustomerQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {CustomerColumns}
                FROM {TableCustomers}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<CustomerDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {CustomerColumns}
                FROM {TableCustomers}
                WHERE IsDeleted = 0
                ORDER BY Name, Id
                """;

            var rows = await Connection.QueryAsync<CustomerDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }

        public async Task<IReadOnlyList<CustomerSummaryDto>> SearchAsync(
            string term, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {CustomerSummaryColumns}
                FROM {TableCustomers}
                WHERE IsDeleted = 0
                  AND (Name LIKE @Pattern OR PhoneNumber LIKE @Pattern OR SecondaryPhoneNumber LIKE @Pattern)
                ORDER BY Name, Id
                """;

            var rows = await Connection.QueryAsync<CustomerSummaryDto>(
                new CommandDefinition(
                    sql,
                    new { Pattern = $"%{term.Trim()}%" },
                    cancellationToken: cancellationToken));
            return rows.ToList();
        }
    }
}
