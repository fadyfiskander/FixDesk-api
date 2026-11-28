using FixDesk.Domain.Abstractions.Repositories;

namespace FixDesk.Domain.Technicians.Repositories
{
    // Write side (EF Core): add/update. Technicians are never removed; they switch off via Deactivate.
    public interface ITechnicianRepository :
        IAddRepository<Technician>,
        IUpdateRepository<Technician>
    {
        Task<Technician?> GetByIdAsync(TechnicianId id, CancellationToken cancellationToken = default);
    }
}
