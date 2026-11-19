using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Identity;
using FixDesk.Domain.Technicians;
using FixDesk.Domain.Technicians.Repositories;
using MediatR;

namespace FixDesk.Application.Technicians.Commands
{
    // A technician may exist without a system account (owner repairing personally).
    public record CreateTechnicianCommand(
        string FullName,
        string? PhoneNumber = null,
        Guid? UserId = null) : ICommand<Guid>;

    public class CreateTechnicianCommandHandler(ITechnicianRepository technicians)
        : IRequestHandler<CreateTechnicianCommand, Guid>
    {
        public async Task<Guid> Handle(CreateTechnicianCommand request, CancellationToken cancellationToken)
        {
            var technician = Technician.Create(
                request.FullName,
                request.UserId is { } userId ? new UserId(userId) : null,
                request.PhoneNumber);

            await technicians.AddAsync(technician, cancellationToken);
            return technician.Id.Value;
        }
    }
}
