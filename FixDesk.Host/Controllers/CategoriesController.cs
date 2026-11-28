using FixDesk.Application.Categories.Commands;
using FixDesk.Application.Categories.Dtos;
using FixDesk.Application.Categories.Queries;
using FixDesk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public sealed class CategoriesController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllCategoriesQuery(), cancellationToken));

        [HttpGet("active")]
        public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetActive(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllActiveCategoriesQuery(), cancellationToken));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CategoryDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var category = await sender.Send(new GetCategoryByIdQuery(id), cancellationToken);
            return category is null ? NotFound() : Ok(category);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<CategoryDto>> Create(CreateCategoryCommand command, CancellationToken cancellationToken)
        {
            var id = await sender.Send(command, cancellationToken);
            var category = await sender.Send(new GetCategoryByIdQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, category);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Rename(
            Guid id, RenameCategoryRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new RenameCategoryCommand(id, request.Name), cancellationToken);
            return NoContent();
        }

        // Lookups are never deleted: they switch on/off (IsActive).
        [HttpPatch("{id:guid}/active")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> SetActive(
            Guid id, SetCategoryActiveRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new SetCategoryActiveCommand(id, request.IsActive), cancellationToken);
            return NoContent();
        }
    }

    public sealed record RenameCategoryRequest(string Name);

    public sealed record SetCategoryActiveRequest(bool IsActive);
}
