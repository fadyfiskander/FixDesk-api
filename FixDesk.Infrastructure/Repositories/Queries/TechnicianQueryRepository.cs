using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.Technicians.Contracts;
using FixDesk.Application.Technicians.Dtos;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class TechnicianQueryRepository : QueryRepository, ITechnicianQueryRepository
    {
        private const string TechnicianColumns = "Id, FullName, PhoneNumber, UserId, IsActive";

        public TechnicianQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<TechnicianDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {TechnicianColumns}
                FROM {TableTechnicians}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<TechnicianDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<TechnicianDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {TechnicianColumns}
                FROM {TableTechnicians}
                ORDER BY FullName, Id
                """;

            var rows = await Connection.QueryAsync<TechnicianDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }

        public async Task<IReadOnlyList<TechnicianDto>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {TechnicianColumns}
                FROM {TableTechnicians}
                WHERE IsActive = 1
                ORDER BY FullName, Id
                """;

            var rows = await Connection.QueryAsync<TechnicianDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }

        public async Task<TechnicianDto?> GetCurrentAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {TechnicianColumns}
                FROM {TableTechnicians}
                WHERE UserId = @UserId
                """;

            return await Connection.QueryFirstOrDefaultAsync<TechnicianDto>(
                new CommandDefinition(sql, new { UserId = UserId }, cancellationToken: cancellationToken));
        }
    }
}
