using FixDesk.Application.RepairTickets.Commands;
using FixDesk.Application.RepairTickets.Dtos;
using FixDesk.Application.RepairTickets.Queries;
using FixDesk.Domain.RepairTickets;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    public sealed class RepairTicketsController(ISender sender) : ControllerBase
    {
        // ===== Read =====

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<RepairTicketSummaryDto>>> GetSummaries(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetTicketSummariesQuery(), cancellationToken));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RepairTicketDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var ticket = await sender.Send(new GetTicketByIdQuery(id), cancellationToken);
            return ticket is null ? NotFound() : Ok(ticket);
        }

        [HttpGet("by-number/{ticketNumber:long}")]
        public async Task<ActionResult<RepairTicketDto>> GetByNumber(long ticketNumber, CancellationToken cancellationToken)
        {
            var ticket = await sender.Send(new GetTicketByNumberQuery(ticketNumber), cancellationToken);
            return ticket is null ? NotFound() : Ok(ticket);
        }

        [HttpGet("by-customer/{customerId:guid}")]
        public async Task<ActionResult<IReadOnlyList<RepairTicketSummaryDto>>> GetByCustomer(
            Guid customerId, CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetCustomerTicketsQuery(customerId), cancellationToken));

        // ===== Children (each has its own use case list) =====

        [HttpGet("{id:guid}/quotes")]
        public async Task<ActionResult<IReadOnlyList<TicketQuoteDto>>> GetQuotes(
            Guid id, CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetTicketQuotesQuery(id), cancellationToken));

        [HttpGet("{id:guid}/payments")]
        public async Task<ActionResult<IReadOnlyList<PaymentDto>>> GetPayments(
            Guid id, CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetTicketPaymentsQuery(id), cancellationToken));

        [HttpGet("{id:guid}/notes")]
        public async Task<ActionResult<IReadOnlyList<TicketNoteDto>>> GetNotes(
            Guid id, CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetTicketNotesQuery(id), cancellationToken));

        [HttpGet("{id:guid}/history")]
        public async Task<ActionResult<IReadOnlyList<TicketStatusHistoryDto>>> GetHistory(
            Guid id, CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetTicketStatusHistoryQuery(id), cancellationToken));

        // ===== Lifecycle =====

        [HttpPost]
        public async Task<ActionResult<RepairTicketDto>> Open(OpenTicketCommand command, CancellationToken cancellationToken)
        {
            var id = await sender.Send(command, cancellationToken);
            var ticket = await sender.Send(new GetTicketByIdQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, ticket);
        }

        // One entry point for the state machine (the domain enforces the rules).
        [HttpPost("{id:guid}/transitions")]
        public async Task<IActionResult> Transition(
            Guid id, TransitionRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new AdvanceTicketStateCommand(
                id, request.TargetState, request.ByUserId,
                request.WarrantyDays, request.AllowOutstandingBalance), cancellationToken);
            return NoContent();
        }

        // ===== Quotes =====

        [HttpPost("{id:guid}/quotes")]
        public async Task<ActionResult<TicketQuoteDto>> SubmitQuote(
            Guid id, SubmitQuoteRequest request, CancellationToken cancellationToken)
        {
            var quoteId = await sender.Send(
                new SubmitTicketQuoteCommand(id, request.AmountInCents, request.Reason, request.ByUserId), cancellationToken);

            var quotes = await sender.Send(new GetTicketQuotesQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetQuotes), new { id }, quotes.Single(q => q.Id == quoteId));
        }

        [HttpPost("{id:guid}/quotes/{quoteId:guid}/approve")]
        public async Task<IActionResult> ApproveQuote(
            Guid id, Guid quoteId, ApproveQuoteRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new ApproveTicketQuoteCommand(id, quoteId, request.ByUserId), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id:guid}/quotes/{quoteId:guid}/reject")]
        public async Task<IActionResult> RejectQuote(
            Guid id, Guid quoteId, RejectQuoteRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(
                new RejectTicketQuoteCommand(id, quoteId, request.ByUserId, request.RejectReason), cancellationToken);
            return NoContent();
        }

        // ===== Payments (immutable: corrections are reversals) =====

        [HttpPost("{id:guid}/payments")]
        public async Task<ActionResult<PaymentDto>> AddPayment(
            Guid id, AddPaymentRequest request, CancellationToken cancellationToken)
        {
            var paymentId = await sender.Send(
                new AddTicketPaymentCommand(id, request.AmountInCents, request.ByUserId), cancellationToken);

            var payments = await sender.Send(new GetTicketPaymentsQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetPayments), new { id }, payments.Single(p => p.Id == paymentId));
        }

        [HttpPost("{id:guid}/payments/{originalPaymentId:guid}/reversals")]
        public async Task<ActionResult<PaymentDto>> AddReversal(
            Guid id, Guid originalPaymentId, AddReversalRequest request, CancellationToken cancellationToken)
        {
            var paymentId = await sender.Send(
                new AddTicketPaymentReversalCommand(id, originalPaymentId, request.AmountInCents, request.ByUserId), cancellationToken);

            var payments = await sender.Send(new GetTicketPaymentsQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetPayments), new { id }, payments.Single(p => p.Id == paymentId));
        }

        // ===== Notes (add-only) =====

        [HttpPost("{id:guid}/notes")]
        public async Task<ActionResult<TicketNoteDto>> AddNote(
            Guid id, AddNoteRequest request, CancellationToken cancellationToken)
        {
            var noteId = await sender.Send(
                new AddTicketNoteCommand(id, request.Content, request.ByUserId), cancellationToken);

            var notes = await sender.Send(new GetTicketNotesQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetNotes), new { id }, notes.Single(n => n.Id == noteId));
        }

        // ===== Field updates (closed tickets refuse everything via the domain) =====

        [HttpPut("{id:guid}/diagnosis")]
        public async Task<IActionResult> UpdateDiagnosis(
            Guid id, UpdateDiagnosisRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new UpdateTicketDiagnosisCommand(id, request.Diagnosis), cancellationToken);
            return NoContent();
        }

        [HttpPut("{id:guid}/reported-issue")]
        public async Task<IActionResult> UpdateReportedIssue(
            Guid id, UpdateReportedIssueRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new UpdateTicketReportedIssueCommand(id, request.ReportedIssue), cancellationToken);
            return NoContent();
        }

        [HttpPut("{id:guid}/inspection-fee")]
        public async Task<IActionResult> SetInspectionFee(
            Guid id, SetInspectionFeeRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new SetTicketInspectionFeeCommand(id, request.FeeInCents), cancellationToken);
            return NoContent();
        }

        [HttpPut("{id:guid}/expected-delivery")]
        public async Task<IActionResult> SetExpectedDelivery(
            Guid id, SetExpectedDeliveryRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new SetTicketExpectedDeliveryCommand(id, request.ExpectedDeliveryAtUtc), cancellationToken);
            return NoContent();
        }

        [HttpPut("{id:guid}/reception-condition")]
        public async Task<IActionResult> SetReceptionCondition(
            Guid id, SetReceptionConditionRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(
                new SetTicketReceptionConditionCommand(id, request.PhysicalStatus, request.DefectDescription), cancellationToken);
            return NoContent();
        }

        [HttpPut("{id:guid}/technician")]
        public async Task<IActionResult> AssignTechnician(
            Guid id, AssignTechnicianRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new AssignTicketTechnicianCommand(id, request.TechnicianUserId), cancellationToken);
            return NoContent();
        }

        // ===== Accessories =====

        [HttpPost("{id:guid}/accessories")]
        public async Task<IActionResult> AddAccessory(
            Guid id, AddAccessoryRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new AddTicketAccessoryCommand(id, request.AccessoryName, request.Description), cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:guid}/accessories/{accessoryName}")]
        public async Task<IActionResult> RemoveAccessory(
            Guid id, string accessoryName, CancellationToken cancellationToken)
        {
            await sender.Send(new RemoveTicketAccessoryCommand(id, accessoryName), cancellationToken);
            return NoContent();
        }
    }

    public sealed record TransitionRequest(
        RepairTicketState TargetState,
        Guid ByUserId,
        int? WarrantyDays = null,
        bool AllowOutstandingBalance = false);

    public sealed record SubmitQuoteRequest(long AmountInCents, string Reason, Guid ByUserId);

    public sealed record ApproveQuoteRequest(Guid ByUserId);

    public sealed record RejectQuoteRequest(Guid ByUserId, string? RejectReason = null);

    public sealed record AddPaymentRequest(long AmountInCents, Guid ByUserId);

    public sealed record AddReversalRequest(long AmountInCents, Guid ByUserId);

    public sealed record AddNoteRequest(string Content, Guid ByUserId);

    public sealed record UpdateDiagnosisRequest(string Diagnosis);

    public sealed record UpdateReportedIssueRequest(string ReportedIssue);

    public sealed record SetInspectionFeeRequest(long? FeeInCents);

    public sealed record SetExpectedDeliveryRequest(DateTime? ExpectedDeliveryAtUtc);

    public sealed record SetReceptionConditionRequest(string PhysicalStatus, string DefectDescription);

    public sealed record AssignTechnicianRequest(Guid? TechnicianUserId);

    public sealed record AddAccessoryRequest(string AccessoryName, string? Description = null);
}
