using FixDesk.Domain.Abstractions.Repositories;

namespace FixDesk.Domain.Brands.Repositories
{
    // Write side (EF Core): add/update. Lookups are never removed; they switch off via Deactivate.
    public interface IBrandRepository :
        IAddRepository<Brand>,
        IUpdateRepository<Brand>
    {
        Task<Brand?> GetByIdAsync(BrandId id, CancellationToken cancellationToken = default);
    }
}
