using FixDesk.Application.Technicians.Contracts;
using FixDesk.Application.Technicians.Dtos;
using MediatR;

namespace FixDesk.Application.Technicians.Queries
{
    // Active only (assignment dropdowns).
    public record GetAllActiveTechniciansQuery : IRequest<IReadOnlyList<TechnicianDto>>;

    public class GetAllActiveTechniciansQueryHandler(ITechnicianQueryRepository technicians)
        : IRequestHandler<GetAllActiveTechniciansQuery, IReadOnlyList<TechnicianDto>>
    {
        public Task<IReadOnlyList<TechnicianDto>> Handle(GetAllActiveTechniciansQuery request, CancellationToken cancellationToken) =>
            technicians.GetAllActiveAsync(cancellationToken);
    }
}
