using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Identity;
using FixDesk.Domain.Identity.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FixDesk.Application.Identity.Commands
{
    public record ChangeUserPasswordCommand(Guid Id, string NewPassword) : ICommand;

    public class ChangeUserPasswordCommandHandler(
        IUserRepository users,
        IPasswordHasher<User> passwordHasher)
        : IRequestHandler<ChangeUserPasswordCommand>
    {
        public async Task Handle(ChangeUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = Ensure.Found(
                await users.GetByIdAsync(new UserId(request.Id), cancellationToken), "User");

            user.UpdatePasswordHash(passwordHasher.HashPassword(user, request.NewPassword));

            await users.UpdateAsync(user, cancellationToken);
        }
    }
}
