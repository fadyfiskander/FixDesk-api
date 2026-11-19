using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Identity;
using FixDesk.Domain.Identity.Repositories;
using MediatR;

namespace FixDesk.Application.Identity.Commands
{
    // User accounts are never deleted (login + audit history); they switch on/off.
    public record SetUserActiveCommand(Guid Id, bool IsActive) : ICommand;

    public class SetUserActiveCommandHandler(IUserRepository user_Repository)
        : IRequestHandler<SetUserActiveCommand>
    {
        public async Task Handle(SetUserActiveCommand request, CancellationToken cancellationToken)
        {
            var user = Ensure.Found(
                await user_Repository.GetByIdAsync(new UserId(request.Id), cancellationToken), "User");

            if (request.IsActive) user.Activate();
            else user.Deactivate();

            await user_Repository.UpdateAsync(user, cancellationToken);
        }
    }
}
