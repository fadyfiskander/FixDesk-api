using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.RepairTickets.Dtos;
using MediatR;

namespace FixDesk.Application.RepairTickets.Queries
{
    // Payment + reversal ledger of a ticket, chronological.
    public record GetTicketPaymentsQuery(Guid TicketId) : IRequest<IReadOnlyList<PaymentDto>>;

    public class GetTicketPaymentsQueryHandler(IPaymentQueryRepository payments)
        : IRequestHandler<GetTicketPaymentsQuery, IReadOnlyList<PaymentDto>>
    {
        public Task<IReadOnlyList<PaymentDto>> Handle(GetTicketPaymentsQuery request, CancellationToken cancellationToken) =>
            payments.GetAllByTicketIdAsync(request.TicketId, cancellationToken);
    }
}
