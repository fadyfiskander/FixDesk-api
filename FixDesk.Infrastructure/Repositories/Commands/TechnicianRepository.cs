using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Technicians;
using FixDesk.Domain.Technicians.Repositories;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class TechnicianRepository : WriteRepository<Technician>, ITechnicianRepository
    {
        public TechnicianRepository(AppDbContext context, ICurrentUserContext currentUser)
            : base(context, currentUser)
        {
        }

        public async Task<Technician?> GetByIdAsync(TechnicianId id, CancellationToken cancellationToken = default)
            => await Set.FindAsync([id], cancellationToken);
    }
}
