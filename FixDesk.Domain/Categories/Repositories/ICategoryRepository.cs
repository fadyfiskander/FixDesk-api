using FixDesk.Domain.Abstractions.Repositories;

namespace FixDesk.Domain.Categories.Repositories
{
    // Write side (EF Core): add/update. Lookups are never removed; they switch off via Deactivate.
    public interface ICategoryRepository :
        IAddRepository<Category>,
        IUpdateRepository<Category>
    {
        Task<Category?> GetByIdAsync(CategoryId id, CancellationToken cancellationToken = default);
    }
}
