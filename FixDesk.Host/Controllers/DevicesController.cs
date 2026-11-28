using FixDesk.Application.Devices.Commands;
using FixDesk.Application.Devices.Dtos;
using FixDesk.Application.Devices.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [ApiController]
    [Route("api/devices")]
    public sealed class DevicesController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<IReadOnlyList<DeviceDto>>> GetAll(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllDevicesQuery(), cancellationToken));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<DeviceDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var device = await sender.Send(new GetDeviceByIdQuery(id), cancellationToken);
            return device is null ? NotFound() : Ok(device);
        }

        [HttpGet("by-customer/{customerId:guid}")]
        public async Task<ActionResult<IReadOnlyList<DeviceSummaryDto>>> GetByCustomer(
            Guid customerId, CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetCustomerDevicesQuery(customerId), cancellationToken));

        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<DeviceDto>> Create(CreateDeviceCommand command, CancellationToken cancellationToken)
        {
            var id = await sender.Send(command, cancellationToken);
            var device = await sender.Send(new GetDeviceByIdQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, device);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Update(
            Guid id, UpdateDeviceRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new UpdateDeviceCommand(
                id, request.Model, request.BrandId, request.CategoryId,
                request.CustomerId, request.SerialNumber), cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await sender.Send(new DeleteDeviceCommand(id), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id:guid}/restore")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
        {
            await sender.Send(new RestoreDeviceCommand(id), cancellationToken);
            return NoContent();
        }
    }

    public sealed record UpdateDeviceRequest(
        string Model,
        Guid BrandId,
        Guid CategoryId,
        Guid CustomerId,
        string? SerialNumber = null);
}
