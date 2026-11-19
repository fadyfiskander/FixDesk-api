using FixDesk.Application.Identity.Contracts;
using FixDesk.Application.Identity.Dtos;
using MediatR;

namespace FixDesk.Application.Identity.Queries
{
    public record GetAllUsersQuery : IRequest<IReadOnlyList<UserDto>>;

    public class GetAllUsersQueryHandler(IUserQueryRepository users)
        : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>
    {
        public Task<IReadOnlyList<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken) =>
            users.GetAllAsync(cancellationToken);
    }
}
