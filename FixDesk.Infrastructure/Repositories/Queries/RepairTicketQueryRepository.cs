using Dapper;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using FixDesk.Domain.Payments;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.TicketQuotes;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Queries.Bases;
using System.Data;
using System.Text.Json;

namespace FixDesk.Infrastructure.Repositories.Queries
{
    internal sealed class RepairTicketQueryRepository : QueryRepository, IRepairTicketQueryRepository
    {
        // Money rule of the Domain (section 9), expressed once here for the read side:
        // approved quote -> its amount; rejected ticket -> min(inspection fee, latest amount); otherwise the fee.
        private const string DueAmountSql = """
            CASE
                WHEN x.ApprovedAmount IS NOT NULL THEN x.ApprovedAmount
                WHEN x.TicketState = @RejectedState AND x.LatestAmount IS NOT NULL
                     THEN min(COALESCE(x.InspectionFeeInCents, 0), x.LatestAmount)
                ELSE COALESCE(x.InspectionFeeInCents, 0)
            END
            """;

        private const string RootSourceSql = $"""
            SELECT t.Id, t.TicketNumber, t.TicketState, t.CreatedAtUtc, t.ExpectedDeliveryAtUtc,
                   t.CustomerId, t.DeviceId,
                   t.ReportedIssue, t.Accessories, t.ReceptionCondition, t.InspectionFeeInCents,
                   t.Diagnosis, t.AssignedTechnicianId, t.WarrantyDays, t.WarrantyStartDateUtc,
                   (SELECT q.AmountInCents
                      FROM {TableTicketQuotes} q
                     WHERE q.RepairTicketId = t.Id AND q.Status = @ApprovedStatus
                     ORDER BY q.VersionNumber DESC
                     LIMIT 1) AS ApprovedAmount,
                   (SELECT qq.AmountInCents
                      FROM {TableTicketQuotes} qq
                     WHERE qq.RepairTicketId = t.Id
                     ORDER BY qq.VersionNumber DESC
                     LIMIT 1) AS LatestAmount,
                   (SELECT COALESCE(SUM(CASE p.Type
                          WHEN @PaymentType THEN p.AmountInCents
                          WHEN @ReversalType THEN -p.AmountInCents END), 0)
                      FROM {TablePayments} p
                     WHERE p.RepairTicketId = t.Id) AS TotalPaidCents
            FROM {TableRepairTickets} t
            """;

        private const string JoinedTablesSql = $"""
            JOIN {TableCustomers} cu ON cu.Id = x.CustomerId
            JOIN {TableDevices} dv ON dv.Id = x.DeviceId
            """;

        private const string DetailColumnsSql = $"""
            SELECT x.Id, x.TicketNumber, x.TicketState, x.CreatedAtUtc, x.ExpectedDeliveryAtUtc,
                   cu.Id AS CustomerId, cu.Name AS CustomerName, cu.PhoneNumber AS CustomerPhoneNumber,
                   dv.Id AS DeviceId, dv.Model AS DeviceModel, dv.SerialNumber AS DeviceSerialNumber,
                   x.ReportedIssue,
                   x.ReceptionCondition AS ReceptionConditionJson,
                   x.Accessories AS AccessoriesJson,
                   x.InspectionFeeInCents, x.Diagnosis, x.AssignedTechnicianId,
                   x.WarrantyDays, x.WarrantyStartDateUtc,
                   {DueAmountSql} AS DueAmountInCents,
                   x.TotalPaidCents AS TotalPaidInCents,
                   ({DueAmountSql}) - x.TotalPaidCents AS RemainingAmountInCents
            """;

        private const string SummaryColumnsSql = $"""
            SELECT x.Id, x.TicketNumber, x.TicketState, x.CreatedAtUtc, x.ExpectedDeliveryAtUtc,
                   cu.Id AS CustomerId, cu.Name AS CustomerName, cu.PhoneNumber AS CustomerPhoneNumber,
                   dv.Id AS DeviceId, dv.Model AS DeviceModel,
                   {DueAmountSql} AS DueAmountInCents,
                   x.TotalPaidCents AS TotalPaidInCents,
                   ({DueAmountSql}) - x.TotalPaidCents AS RemainingAmountInCents
            """;

        private const string SummarySelectSql = $"""
            {SummaryColumnsSql}
            FROM ({RootSourceSql}) x
            {JoinedTablesSql}
            """;

        private const string QuoteColumns = """
            Id, RepairTicketId, VersionNumber, AmountInCents, Reason, Status,
            CreatedAtUtc, ActionAtUtc, ActionByUserId, RejectReason
            """;

        private const string PaymentColumns =
            "Id, RepairTicketId, Type, AmountInCents, OriginalPaymentId, CreatedByUserId, CreatedAtUtc";

        private const string NoteColumns =
            "Id, RepairTicketId, Content, CreatedByUserId, CreatedAtUtc";

        private const string HistoryColumns =
            "Id, RepairTicketId, FromState, ToState, ChangedByUserId, ChangedAtUtc";

        private static readonly JsonSerializerOptions ReadJsonOptions = new(JsonSerializerDefaults.Web);

        public RepairTicketQueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser) : base(connectionFactory, currentUser)
        {
        }

        public Task<RepairTicketDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var parameters = BaseTicketParameters();
            parameters.Add("Id", id);

            return GetDetailAsync("WHERE x.Id = @Id", "@Id", parameters, cancellationToken);
        }

        public Task<RepairTicketDto?> GetByTicketNumberAsync(
            long ticketNumber, CancellationToken cancellationToken = default)
        {
            var parameters = BaseTicketParameters();
            parameters.Add("TicketNumber", ticketNumber);

            var ticketId = $"(SELECT Id FROM {TableRepairTickets} WHERE TicketNumber = @TicketNumber)";
            return GetDetailAsync("WHERE x.TicketNumber = @TicketNumber", ticketId, parameters, cancellationToken);
        }

        public async Task<IReadOnlyList<RepairTicketSummaryDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var sql = $"""
                {SummarySelectSql}
                ORDER BY x.CreatedAtUtc DESC, x.Id
                """;

            var rows = await Connection.QueryAsync<RepairTicketSummaryDto>(
                new CommandDefinition(sql, BaseTicketParameters(), cancellationToken: cancellationToken));
            return rows.ToList();
        }

        public async Task<IReadOnlyList<RepairTicketSummaryDto>> GetAllByCustomerIdAsync(
            Guid customerId, CancellationToken cancellationToken = default)
        {
            var parameters = BaseTicketParameters();
            parameters.Add("CustomerId", customerId);

            var sql = $"""
                {SummarySelectSql}
                WHERE cu.Id = @CustomerId
                ORDER BY x.CreatedAtUtc DESC, x.Id
                """;

            var rows = await Connection.QueryAsync<RepairTicketSummaryDto>(
                new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
            return rows.ToList();
        }

        // One command returns the root plus every child collection (five result sets).
        private async Task<RepairTicketDto?> GetDetailAsync(
            string rootWhere,
            string ticketIdExpression,
            DynamicParameters parameters,
            CancellationToken cancellationToken)
        {
            var sql = BuildDetailSql(rootWhere, ticketIdExpression);
            var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);

            // A multi-result reader keeps the connection open until it is disposed, so the
            // lifetime is managed here; the connection is only closed if this method opened it.
            var openedHere = Connection.State != ConnectionState.Open;
            if (openedHere)
                await Connection.OpenAsync(cancellationToken);

            try
            {
                using var multi = await Connection.QueryMultipleAsync(command);

                var root = await multi.ReadFirstOrDefaultAsync<RepairTicketRow>();
                if (root is null)
                    return null;

                var quotes = (await multi.ReadAsync<TicketQuoteDto>()).ToList();
                var payments = (await multi.ReadAsync<PaymentDto>()).ToList();
                var notes = (await multi.ReadAsync<TicketNoteDto>()).ToList();
                var history = (await multi.ReadAsync<TicketStatusHistoryDto>()).ToList();

                return ToDto(root, quotes, payments, notes, history);
            }
            finally
            {
                if (openedHere)
                    await Connection.CloseAsync();
            }
        }

        private static string BuildDetailSql(string rootWhere, string ticketIdExpression) => $"""
            {DetailColumnsSql}
            FROM ({RootSourceSql}) x
            {JoinedTablesSql}
            {rootWhere};

            SELECT {QuoteColumns}
            FROM {TableTicketQuotes}
            WHERE RepairTicketId = {ticketIdExpression}
            ORDER BY VersionNumber;

            SELECT {PaymentColumns}
            FROM {TablePayments}
            WHERE RepairTicketId = {ticketIdExpression}
            ORDER BY CreatedAtUtc, Id;

            SELECT {NoteColumns}
            FROM {TableTicketNotes}
            WHERE RepairTicketId = {ticketIdExpression}
            ORDER BY CreatedAtUtc, Id;

            SELECT {HistoryColumns}
            FROM {TableTicketStatusHistory}
            WHERE RepairTicketId = {ticketIdExpression}
            ORDER BY ChangedAtUtc, ToState, Id;
            """;

        // One shared parameter set: Dapper ignores parameters a particular query never references.
        private static DynamicParameters BaseTicketParameters()
        {
            var parameters = new DynamicParameters();
            parameters.Add("ApprovedStatus", (int)QuoteStatus.Approved);
            parameters.Add("RejectedState", (int)RepairTicketState.Rejected);
            parameters.Add("PaymentType", (int)PaymentType.Payment);
            parameters.Add("ReversalType", (int)PaymentType.Reversal);
            return parameters;
        }

        private static RepairTicketDto ToDto(
            RepairTicketRow row,
            IReadOnlyList<TicketQuoteDto> quotes,
            IReadOnlyList<PaymentDto> payments,
            IReadOnlyList<TicketNoteDto> notes,
            IReadOnlyList<TicketStatusHistoryDto> history)
            => new(
                row.Id,
                row.TicketNumber,
                row.TicketState,
                row.CreatedAtUtc,
                row.ExpectedDeliveryAtUtc,
                row.CustomerId,
                row.CustomerName,
                row.CustomerPhoneNumber,
                row.DeviceId,
                row.DeviceModel,
                row.DeviceSerialNumber,
                row.ReportedIssue,
                ParseCondition(row.ReceptionConditionJson),
                ParseAccessories(row.AccessoriesJson),
                row.InspectionFeeInCents,
                row.Diagnosis,
                row.AssignedTechnicianId,
                row.WarrantyDays,
                row.WarrantyStartDateUtc,
                row.DueAmountInCents,
                row.TotalPaidInCents,
                row.RemainingAmountInCents,
                quotes,
                payments,
                notes,
                history);

        private static DeviceConditionDto ParseCondition(string json)
            => JsonSerializer.Deserialize<DeviceConditionDto>(json, ReadJsonOptions)
                ?? throw new InvalidOperationException("Empty device condition JSON.");

        private static IReadOnlyList<DeviceAttachment> ParseAccessories(string? json)
            => string.IsNullOrEmpty(json)
                ? []
                : JsonSerializer.Deserialize<List<DeviceAttachment>>(json, ReadJsonOptions) ?? [];

        private sealed record RepairTicketRow(
            Guid Id,
            long TicketNumber,
            RepairTicketState TicketState,
            DateTime CreatedAtUtc,
            DateTime? ExpectedDeliveryAtUtc,
            Guid CustomerId,
            string CustomerName,
            string CustomerPhoneNumber,
            Guid DeviceId,
            string DeviceModel,
            string? DeviceSerialNumber,
            string ReportedIssue,
            string ReceptionConditionJson,
            string? AccessoriesJson,
            long? InspectionFeeInCents,
            string? Diagnosis,
            Guid? AssignedTechnicianId,
            int? WarrantyDays,
            DateTime? WarrantyStartDateUtc,
            long DueAmountInCents,
            long TotalPaidInCents,
            long RemainingAmountInCents);
    }
}
