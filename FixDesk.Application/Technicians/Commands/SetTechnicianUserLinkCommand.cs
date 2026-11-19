using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Identity;
using FixDesk.Domain.Technicians;
using FixDesk.Domain.Technicians.Repositories;
using MediatR;

namespace FixDesk.Application.Technicians.Commands
{
    // Links or unlinks (null) a system account to the technician record.
    public record SetTechnicianUserLinkCommand(Guid Id, Guid? UserId) : ICommand;

    public class SetTechnicianUserLinkCommandHandler(ITechnicianRepository technicians)
        : IRequestHandler<SetTechnicianUserLinkCommand>
    {
        public async Task Handle(SetTechnicianUserLinkCommand request, CancellationToken cancellationToken)
        {
            var technician = Ensure.Found(
                await technicians.GetByIdAsync(new TechnicianId(request.Id), cancellationToken), "Technician");

            if (request.UserId is { } userId) technician.LinkUser(new UserId(userId));
            else technician.UnlinkUser();

            await technicians.UpdateAsync(technician, cancellationToken);
        }
    }
}
