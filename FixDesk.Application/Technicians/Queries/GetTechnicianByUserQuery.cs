using FixDesk.Application.Technicians.Contracts;
using FixDesk.Application.Technicians.Dtos;
using MediatR;

namespace FixDesk.Application.Technicians.Queries
{
    // Resolves the technician profile behind a login (ticket assignment flow).
    public record GetTechnicianByUserQuery(Guid UserId) : IRequest<TechnicianDto?>;

    public class GetTechnicianByUserQueryHandler(ITechnicianQueryRepository technicians)
        : IRequestHandler<GetTechnicianByUserQuery, TechnicianDto?>
    {
        public Task<TechnicianDto?> Handle(GetTechnicianByUserQuery request, CancellationToken cancellationToken) =>
            technicians.GetByUserIdAsync(request.UserId, cancellationToken);
    }
}
