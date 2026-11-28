using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Identity;

namespace FixDesk.Application.RepairTickets.Commands;

// Single session accessor for the repair-ticket use cases: the handler inherits it and
// reads the authenticated identity from ICurrentUserContext instead of asking for it
// in the command. Every member is the safe/guarded form of what the context offers.
public class BaseCommand(ICurrentUserContext currentUser)
{
    protected ICurrentUserContext CurrentUser { get; } = currentUser;

    public Guid UserId
    {
        get
        {
            var userId = CurrentUser.UserId;
            if (userId == Guid.Empty)
                throw new ArgumentNullException(nameof(userId), "UserId is not valid");

            return userId;
        }
    }

    public UserRole Role => CurrentUser.Role;

    public bool IsOwner => CurrentUser.IsOwner;
}
