using FixDesk.Application.Brands.Commands;
using FixDesk.Application.Brands.Dtos;
using FixDesk.Application.Brands.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [ApiController]
    [Route("api/brands")]
    public sealed class BrandsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAll(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllBrandsQuery(), cancellationToken));

        [HttpGet("active")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetActive(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllActiveBrandsQuery(), cancellationToken));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BrandDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var brand = await sender.Send(new GetBrandByIdQuery(id), cancellationToken);
            return brand is null ? NotFound() : Ok(brand);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<BrandDto>> Create(CreateBrandCommand command, CancellationToken cancellationToken)
        {
            var id = await sender.Send(command, cancellationToken);
            var brand = await sender.Send(new GetBrandByIdQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, brand);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Rename(
            Guid id, RenameBrandRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new RenameBrandCommand(id, request.Name), cancellationToken);
            return NoContent();
        }

        // Lookups are never deleted: they switch on/off (IsActive).
        [HttpPatch("{id:guid}/active")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> SetActive(
            Guid id, SetBrandActiveRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new SetBrandActiveCommand(id, request.IsActive), cancellationToken);
            return NoContent();
        }
    }

    public sealed record RenameBrandRequest(string Name);
    public sealed record SetBrandActiveRequest(bool IsActive);
}
