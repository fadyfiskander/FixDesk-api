using FixDesk.Application.Technicians.Commands;
using FixDesk.Application.Technicians.Dtos;
using FixDesk.Application.Technicians.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [ApiController]
    [Route("api/technicians")]
    public sealed class TechniciansController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<IReadOnlyList<TechnicianDto>>> GetAll(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllTechniciansQuery(), cancellationToken));

        [HttpGet("active")]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<IReadOnlyList<TechnicianDto>>> GetActive(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllActiveTechniciansQuery(), cancellationToken));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<TechnicianDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var technician = await sender.Send(new GetTechnicianByIdQuery(id), cancellationToken);
            return technician is null ? NotFound() : Ok(technician);
        }

        [HttpGet("by-user/{userId:guid}")]
        public async Task<ActionResult<TechnicianDto>> GetByUser(Guid userId, CancellationToken cancellationToken)
        {
            var technician = await sender.Send(new GetTechnicianByUserQuery(userId), cancellationToken);
            return technician is null ? NotFound() : Ok(technician);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<TechnicianDto>> Create(CreateTechnicianCommand command, CancellationToken cancellationToken)
        {
            var id = await sender.Send(command, cancellationToken);
            var technician = await sender.Send(new GetTechnicianByIdQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, technician);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Update(
            Guid id, UpdateTechnicianRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new UpdateTechnicianCommand(id, request.FullName, request.PhoneNumber), cancellationToken);
            return NoContent();
        }

        // Technicians are never deleted; they switch on/off.
        [HttpPatch("{id:guid}/active")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> SetActive(
            Guid id, SetTechnicianActiveRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new SetTechnicianActiveCommand(id, request.IsActive), cancellationToken);
            return NoContent();
        }

        // Links or unlinks (null) the technician's system account.
        [HttpPut("{id:guid}/user-link")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> SetUserLink(
            Guid id, SetUserLinkRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new SetTechnicianUserLinkCommand(id, request.UserId), cancellationToken);
            return NoContent();
        }
    }

    public sealed record UpdateTechnicianRequest(string FullName, string? PhoneNumber = null);

    public sealed record SetTechnicianActiveRequest(bool IsActive);

    public sealed record SetUserLinkRequest(Guid? UserId);
}
