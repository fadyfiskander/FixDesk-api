using FixDesk.Application.Settings.Commands;
using FixDesk.Application.Settings.Dtos;
using FixDesk.Application.Settings.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    // Single resource (one settings row); GET before the first save returns 404.
    [ApiController]
    [Route("api/settings")]
    [Authorize(Roles = "Owner")]
    public sealed class ShopSettingsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ShopSettingsDto>> Get(CancellationToken cancellationToken)
        {
            var settings = await sender.Send(new GetShopSettingsQuery(), cancellationToken);
            return settings is null ? NotFound() : Ok(settings);
        }

        [HttpPut]
        public async Task<IActionResult> Save(SaveShopSettingsCommand command, CancellationToken cancellationToken)
        {
            await sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
