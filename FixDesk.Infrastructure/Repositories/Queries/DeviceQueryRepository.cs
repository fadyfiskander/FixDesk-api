using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.Devices.Contracts;
using FixDesk.Application.Devices.Dtos;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class DeviceQueryRepository : QueryRepository, IDeviceQueryRepository
    {
        // Display names come with the row: no extra round-trips for the screens.
        private const string DeviceColumns = """
            d.Id, d.Model, d.SerialNumber,
            d.CategoryId, c.Name AS CategoryName,
            d.BrandId, b.Name AS BrandName,
            d.CustomerId, cu.Name AS CustomerName,
            d.IsDeleted
            """;

        private const string DeviceJoins = $"""
            FROM {TableDevices} d
            JOIN {TableCategories} c ON c.Id = d.CategoryId
            JOIN {TableBrands} b ON b.Id = d.BrandId
            JOIN {TableCustomers} cu ON cu.Id = d.CustomerId
            """;

        public DeviceQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public async Task<DeviceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {DeviceColumns}
                {DeviceJoins}
                WHERE d.Id = @Id
                """;

            return await Connection.QueryFirstOrDefaultAsync<DeviceDto>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<DeviceDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT {DeviceColumns}
                {DeviceJoins}
                WHERE d.IsDeleted = 0
                ORDER BY d.Model, d.Id
                """;

            var rows = await Connection.QueryAsync<DeviceDto>(
                new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.ToList();
        }

        public async Task<IReadOnlyList<DeviceSummaryDto>> GetAllByCustomerIdAsync(
            Guid customerId, CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT d.Id, d.Model, d.SerialNumber,
                       b.Name AS BrandName, c.Name AS CategoryName,
                       d.CustomerId, cu.Name AS CustomerName
                {DeviceJoins}
                WHERE d.IsDeleted = 0 AND d.CustomerId = @CustomerId
                ORDER BY d.Model, d.Id
                """;

            var rows = await Connection.QueryAsync<DeviceSummaryDto>(
                new CommandDefinition(sql, new { CustomerId = customerId }, cancellationToken: cancellationToken));
            return rows.ToList();
        }
    }
}
