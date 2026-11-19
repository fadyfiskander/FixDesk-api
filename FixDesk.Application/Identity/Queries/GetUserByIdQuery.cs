using FixDesk.Application.Identity.Contracts;
using FixDesk.Application.Identity.Dtos;
using MediatR;

namespace FixDesk.Application.Identity.Queries
{
    public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;

    public class GetUserByIdQueryHandler(IUserQueryRepository users)
        : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        public Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken) =>
            users.GetByIdAsync(request.Id, cancellationToken);
    }
}
