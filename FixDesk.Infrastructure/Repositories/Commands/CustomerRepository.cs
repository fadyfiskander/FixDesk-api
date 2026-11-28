using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Customers;
using FixDesk.Domain.Customers.Repositories;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands.Bases;

namespace FixDesk.Infrastructure.Repositories.Commands
{
    internal sealed class CustomerRepository : WriteRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(AppDbContext context, ICurrentUserContext currentUser)
            : base(context, currentUser)
        {
        }

        public async Task<Customer?> GetByIdAsync(CustomerId id, CancellationToken cancellationToken = default)
            => await Set.FindAsync([id], cancellationToken);

        // Customers are never removed physically (reference rule).
        public async override Task RemoveAsync(Customer entity, CancellationToken cancellationToken = default)
        {
            entity.SoftDelete();
            Set.Update(entity);
        }
    }
}
