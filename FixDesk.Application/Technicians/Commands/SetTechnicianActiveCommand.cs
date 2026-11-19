using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Technicians;
using FixDesk.Domain.Technicians.Repositories;
using MediatR;

namespace FixDesk.Application.Technicians.Commands
{
    // Technicians are never deleted (repairs history references them); they switch on/off.
    public record SetTechnicianActiveCommand(Guid Id, bool IsActive) : ICommand;

    public class SetTechnicianActiveCommandHandler(ITechnicianRepository technicians)
        : IRequestHandler<SetTechnicianActiveCommand>
    {
        public async Task Handle(SetTechnicianActiveCommand request, CancellationToken cancellationToken)
        {
            var technician = Ensure.Found(
                await technicians.GetByIdAsync(new TechnicianId(request.Id), cancellationToken), "Technician");

            if (request.IsActive) technician.Activate();
            else technician.Deactivate();

            await technicians.UpdateAsync(technician, cancellationToken);
        }
    }
}
