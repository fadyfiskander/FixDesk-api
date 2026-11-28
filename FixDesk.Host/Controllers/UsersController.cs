using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Identity.Commands;
using FixDesk.Application.Identity.Dtos;
using FixDesk.Application.Identity.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [ApiController]
    [Route("api/users")]
    public sealed class UsersController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(CancellationToken cancellationToken)
            => Ok(await sender.Send(new GetAllUsersQuery(), cancellationToken));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var user = await sender.Send(new GetUserByIdQuery(id), cancellationToken);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpGet("by-username/{username}")]
        public async Task<ActionResult<UserDto>> GetByUsername(string username, CancellationToken cancellationToken)
        {
            var user = await sender.Send(new GetUserByUsernameQuery(username), cancellationToken);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<UserDto>> Create(CreateUserCommand command, CancellationToken cancellationToken)
        {
            var id = await sender.Send(command, cancellationToken);
            var user = await sender.Send(new GetUserByIdQuery(id), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, user);
        }

        [HttpPut("{id:guid}/password")]
        public async Task<IActionResult> ChangePassword(
            Guid id, ChangePasswordRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new ChangeUserPasswordCommand(id, request.NewPassword), cancellationToken);
            return NoContent();
        }

        // Accounts are never deleted; they switch on/off.
        [HttpPatch("{id:guid}/active")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> SetActive(
            Guid id, SetUserActiveRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new SetUserActiveCommand(id, request.IsActive), cancellationToken);
            return NoContent();
        }
    }

    public sealed record ChangePasswordRequest(string NewPassword);

    public sealed record SetUserActiveRequest(bool IsActive);

    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(ISender sender) : ControllerBase
    {
        // JWT issuance comes later; today it returns the account when credentials are correct.
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResult>> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            var user = await sender.Send(new AuthenticateUserQuery(request.Username, request.Password), cancellationToken);
            return user is null ? Unauthorized() : Ok(user);
        }
    }

    public sealed record LoginRequest(string Username, string Password);
}
