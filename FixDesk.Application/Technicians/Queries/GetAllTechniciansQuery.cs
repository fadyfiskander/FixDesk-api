using FixDesk.Application.Technicians.Contracts;
using FixDesk.Application.Technicians.Dtos;
using MediatR;

namespace FixDesk.Application.Technicians.Queries
{
    // All entries including deactivated ones (management screens).
    public record GetAllTechniciansQuery : IRequest<IReadOnlyList<TechnicianDto>>;

    public class GetAllTechniciansQueryHandler(ITechnicianQueryRepository technicians)
        : IRequestHandler<GetAllTechniciansQuery, IReadOnlyList<TechnicianDto>>
    {
        public Task<IReadOnlyList<TechnicianDto>> Handle(GetAllTechniciansQuery request, CancellationToken cancellationToken) =>
            technicians.GetAllAsync(cancellationToken);
    }
}
