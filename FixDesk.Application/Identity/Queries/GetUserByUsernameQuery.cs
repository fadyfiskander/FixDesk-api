using FixDesk.Application.Identity.Contracts;
using FixDesk.Application.Identity.Dtos;
using MediatR;

namespace FixDesk.Application.Identity.Queries
{
    public record GetUserByUsernameQuery(string Username) : IRequest<UserDto?>;

    public class GetUserByUsernameQueryHandler(IUserQueryRepository users)
        : IRequestHandler<GetUserByUsernameQuery, UserDto?>
    {
        public Task<UserDto?> Handle(GetUserByUsernameQuery request, CancellationToken cancellationToken) =>
            users.GetByUsernameAsync(request.Username, cancellationToken);
    }
}
