using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.Identity.Contracts;
using FixDesk.Application.Identity.Dtos;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class UserQueryRepository : QueryRepository, IUserQueryRepository
    {
        // PasswordHash is never selected: authentication data must not leave persistence.
        private const string UserColumns = "Id, Username, DisplayName, Role, IsActive, CreatedAtUtc";

        public UserQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {UserColumns}
                FROM {TableUsers}
                WHERE Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<UserDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {UserColumns}
                FROM {TableUsers}
                ORDER BY DisplayName, Id
                """;

            var rows = await Connection.QueryAsync<UserDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }

        public async Task<UserDto?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {UserColumns}
                FROM {TableUsers}
                WHERE Username = @Username
                """;

            return await Connection.QueryFirstOrDefaultAsync<UserDto>(
                new CommandDefinition(
                    sql,
                    new { Username = username.Trim() },
                    cancellationToken: cancellationToken));
        }
    }
}
