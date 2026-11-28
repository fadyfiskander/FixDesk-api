using FixDesk.Application.Common.Interfaces;

namespace FixDesk.Application.RepairTickets.Commands;

public class BaseCommand(ICurrentUserContext currentUser)
{
    public Guid UserId
    {
        get
        {
            var userId = currentUser.UserId;
            if (userId == Guid.Empty)
                throw new ArgumentNullException(nameof(userId), "UserId is not valid");

            return userId;
        }
    }
}