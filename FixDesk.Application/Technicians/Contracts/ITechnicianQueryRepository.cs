using FixDesk.Application.Technicians.Dtos;

namespace FixDesk.Application.Technicians.Contracts
{
    // Read contract (executed by Dapper in Infrastructure). Returns DTOs only.
    public interface ITechnicianQueryRepository
    {
        Task<TechnicianDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<TechnicianDto>> GetAllAsync(CancellationToken cancellationToken = default);

        // Picker of active technicians on the ticket screen.
        Task<IReadOnlyList<TechnicianDto>> GetAllActiveAsync(CancellationToken cancellationToken = default);

        // The technician linked to the authenticated account (may be absent).
        // The user id comes from the session context, not a parameter.
        Task<TechnicianDto?> GetCurrentAsync(CancellationToken cancellationToken = default);
    }
}
