using Dapper;
using FixDesk.Application.Brands.Contracts;
using FixDesk.Application.Brands.Dtos;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class BrandQueryRepository : QueryRepository, IBrandQueryRepository
    {
        private const string BrandColumns = "Id, Name, IsActive";

        public BrandQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<BrandDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {BrandColumns}
                FROM {TableBrands}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<BrandDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<BrandDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {BrandColumns}
                FROM {TableBrands}
                ORDER BY Name, Id
                """;

            var rows = await Connection.QueryAsync<BrandDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }

        public async Task<IReadOnlyList<BrandDto>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {BrandColumns}
                FROM {TableBrands}
                WHERE IsActive = 1
                ORDER BY Name, Id
                """;

            var rows = await Connection.QueryAsync<BrandDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }
    }
}
