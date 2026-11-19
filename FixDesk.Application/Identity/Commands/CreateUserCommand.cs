using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Identity;
using FixDesk.Domain.Identity.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FixDesk.Application.Identity.Commands
{
    // The password arrives in clear text only here, leaves as a PasswordHasher hash.
    public record CreateUserCommand(
        string Username,
        string Password,
        string DisplayName,
        UserRole Role) : ICommand<Guid>;

    public class CreateUserCommandHandler(
        IUserRepository users,
        IPasswordHasher<User> passwordHasher)
        : IRequestHandler<CreateUserCommand, Guid>
    {
        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            // HashPassword needs a materialized user only as a type carrier.
            var user = User.Create(request.Username, request.Password, request.DisplayName, request.Role, now);
            user.UpdatePasswordHash(passwordHasher.HashPassword(user, request.Password));

            await users.AddAsync(user, cancellationToken);
            return user.Id.Value;
        }
    }
}
