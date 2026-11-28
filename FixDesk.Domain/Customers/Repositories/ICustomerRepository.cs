using FixDesk.Domain.Abstractions.Repositories;

namespace FixDesk.Domain.Customers.Repositories
{
    // Write side (EF Core): add/update/remove (soft delete, IsDeleted).
    public interface ICustomerRepository :
        IAddRepository<Customer>,
        IUpdateRepository<Customer>,
        IRemoveRepository<Customer>
    {
        Task<Customer?> GetByIdAsync(CustomerId id, CancellationToken cancellationToken = default);
    }
}
