using FixDesk.Domain.Technicians;
using FixDesk.Domain.Technicians.Repositories;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class TechnicianRepository : WriteRepository<Technician>, ITechnicianRepository
    {
        public TechnicianRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Technician?> GetByIdAsync(TechnicianId id, CancellationToken cancellationToken = default)
            => await Set.FindAsync([id], cancellationToken);
    }
}
