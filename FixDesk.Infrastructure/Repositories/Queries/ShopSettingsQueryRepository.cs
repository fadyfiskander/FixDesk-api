using Dapper;
using FixDesk.Application.Settings.Contracts;
using FixDesk.Application.Settings.Dtos;
using FixDesk.Domain.Settings;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class ShopSettingsQueryRepository : QueryRepository, IShopSettingsQueryRepository
    {
        private const string SettingsColumns = """
            ShopName, PhoneNumber, Address, InspectionFeeEnabled,
            DefaultInspectionFeeInCents, UpdatedAtUtc
            """;

        public ShopSettingsQueryRepository(ISqliteConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<ShopSettingsDto?> GetAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {SettingsColumns}
                FROM {TableShopSettings}
                WHERE Id = @SingleRowId
                ORDER BY Id
                LIMIT 1
                """;

            return await Connection.QueryFirstOrDefaultAsync<ShopSettingsDto>(
                new CommandDefinition(
                    sql,
                    new { SingleRowId = ShopSettings.SingleRowId },
                    cancellationToken: cancellationToken));
        }
    }
}
