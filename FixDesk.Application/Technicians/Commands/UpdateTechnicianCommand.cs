using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Technicians;
using FixDesk.Domain.Technicians.Repositories;
using MediatR;

namespace FixDesk.Application.Technicians.Commands
{
    public record UpdateTechnicianCommand(Guid Id, string FullName, string? PhoneNumber = null) : ICommand;

    public class UpdateTechnicianCommandHandler(ITechnicianRepository technicians)
        : IRequestHandler<UpdateTechnicianCommand>
    {
        public async Task Handle(UpdateTechnicianCommand request, CancellationToken cancellationToken)
        {
            var technician = Ensure.Found(
                await technicians.GetByIdAsync(new TechnicianId(request.Id), cancellationToken), "Technician");

            technician.UpdateFullName(request.FullName);
            technician.UpdatePhoneNumber(request.PhoneNumber);

            await technicians.UpdateAsync(technician, cancellationToken);
        }
    }
}
