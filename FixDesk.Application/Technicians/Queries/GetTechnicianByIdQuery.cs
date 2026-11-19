using FixDesk.Application.Technicians.Contracts;
using FixDesk.Application.Technicians.Dtos;
using MediatR;

namespace FixDesk.Application.Technicians.Queries
{
    public record GetTechnicianByIdQuery(Guid Id) : IRequest<TechnicianDto?>;

    public class GetTechnicianByIdQueryHandler(ITechnicianQueryRepository technicians)
        : IRequestHandler<GetTechnicianByIdQuery, TechnicianDto?>
    {
        public Task<TechnicianDto?> Handle(GetTechnicianByIdQuery request, CancellationToken cancellationToken) =>
            technicians.GetByIdAsync(request.Id, cancellationToken);
    }
}
