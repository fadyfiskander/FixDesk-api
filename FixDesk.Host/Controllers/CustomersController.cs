using FixDesk.Application.Customers.Commands;
using FixDesk.Application.Customers.Dtos;
using FixDesk.Application.Customers.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public sealed class CustomersController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllCustomersQuery(), cancellationToken));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CustomerDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var customer = await sender.Send(new GetCustomerByIdQuery(id), cancellationToken);
            return customer is null ? NotFound() : Ok(customer);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IReadOnlyList<CustomerSummaryDto>>> Search(
            [FromQuery] string term, CancellationToken cancellationToken)
            => Ok(await sender.Send(new SearchCustomersQuery(term), cancellationToken));

        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<CustomerDto>> Create(CreateCustomerCommand command, CancellationToken cancellationToken)
        {
            var id = await sender.Send(command, cancellationToken);
            var customer = await sender.Send(new GetCustomerByIdQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, customer);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Update(
            Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new UpdateCustomerCommand(
                id, request.Name, request.PhoneNumber, request.SecondaryPhoneNumber,
                request.Email, request.Address, request.Notes), cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await sender.Send(new DeleteCustomerCommand(id), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id:guid}/restore")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
        {
            await sender.Send(new RestoreCustomerCommand(id), cancellationToken);
            return NoContent();
        }
    }

    public sealed record UpdateCustomerRequest(
        string Name,
        string PhoneNumber,
        string? SecondaryPhoneNumber = null,
        string? Email = null,
        string? Address = null,
        string? Notes = null);
}
