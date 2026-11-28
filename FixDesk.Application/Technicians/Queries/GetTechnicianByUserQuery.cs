using FixDesk.Application.Technicians.Contracts;
using FixDesk.Application.Technicians.Dtos;
using MediatR;

namespace FixDesk.Application.Technicians.Queries
{
    // Resolves the technician profile behind the authenticated login (ticket assignment flow).
    public record GetTechnicianByUserQuery : IRequest<TechnicianDto?>;

    public class GetTechnicianByUserQueryHandler(ITechnicianQueryRepository technicians)
        : IRequestHandler<GetTechnicianByUserQuery, TechnicianDto?>
    {
        public Task<TechnicianDto?> Handle(GetTechnicianByUserQuery request, CancellationToken cancellationToken) =>
            technicians.GetCurrentAsync(cancellationToken);
    }
}
