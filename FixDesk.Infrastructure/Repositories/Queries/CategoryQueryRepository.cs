using Dapper;
using FixDesk.Application.Categories.Contracts;
using FixDesk.Application.Categories.Dtos;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class CategoryQueryRepository : QueryRepository, ICategoryQueryRepository
    {
        private const string CategoryColumns = "Id, Name, IsActive";

        public CategoryQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<CategoryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {CategoryColumns}
                FROM {TableCategories}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<CategoryDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {CategoryColumns}
                FROM {TableCategories}
                ORDER BY Name, Id
                """;

            var rows = await Connection.QueryAsync<CategoryDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }

        public async Task<IReadOnlyList<CategoryDto>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {CategoryColumns}
                FROM {TableCategories}
                WHERE IsActive = 1
                ORDER BY Name, Id
                """;

            var rows = await Connection.QueryAsync<CategoryDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }
    }
}