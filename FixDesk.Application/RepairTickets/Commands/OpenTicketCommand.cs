using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.Settings.Queries;
using FixDesk.Domain.RepairTickets;
using FixDesk.Domain.RepairTickets.Repositories;
using MediatR;

namespace FixDesk.Application.RepairTickets.Commands
{
    // Opens a ticket (state Received). The inspection fee defaults to the shop
    // settings when the command leaves it out; passing 0 or null disables it for this ticket.
    // The readable ticket number (FD-000123) comes from the global sequence.
    // The creator is the authenticated user (UserId), never a request parameter.
    public record OpenTicketCommand(
        Guid CustomerId,
        Guid DeviceId,
        string ReportedIssue,
        string PhysicalStatus,
        string DefectDescription,
        IReadOnlyCollection<DeviceAttachment>? Accessories = null,
        DateTime? ExpectedDeliveryAtUtc = null,
        long? InspectionFeeInCents = null) : ICommand<Guid>;

    public class OpenTicketCommandHandler(
        IRepairTicketRepository tickets,
        ITicketNumberSequence ticketNumbers,
        ISender sender,
        ICurrentUserContext currentUser)
        : BaseCommand(currentUser), IRequestHandler<OpenTicketCommand, Guid>
    {
        public async Task<Guid> Handle(OpenTicketCommand request, CancellationToken cancellationToken)
        {
            var shopSettings = await sender.Send(new GetShopSettingsQuery(), cancellationToken);
            var inspectionFee = request.InspectionFeeInCents
                ?? (shopSettings is { InspectionFeeEnabled: true }
                    ? shopSettings.DefaultInspectionFeeInCents
                    : null);

            var ticket = RepairTicket.Create(
                ticketNumber: await ticketNumbers.GetNextAsync(cancellationToken),
                customerId: new Domain.Customers.CustomerId(request.CustomerId),
                deviceId: new Domain.Devices.DeviceId(request.DeviceId),
                reportedIssue: request.ReportedIssue,
                receptionCondition: DeviceCondition.Create(request.PhysicalStatus, request.DefectDescription),
                createdByUserId: UserId,
                createdAtUtc: DateTime.UtcNow,
                inspectionFeeInCents: inspectionFee,
                expectedDeliveryAtUtc: request.ExpectedDeliveryAtUtc,
                accessories: request.Accessories);

            await tickets.AddAsync(ticket, cancellationToken);
            return ticket.Id.Value;
        }
    }
}
