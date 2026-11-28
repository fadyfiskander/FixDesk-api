using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Customers;
using FixDesk.Domain.Customers.Repositories;
using MediatR;

namespace FixDesk.Application.Customers.Commands
{
    // Soft delete: customers are never removed physically (reference rule).
    public record DeleteCustomerCommand(Guid Id) : ICommand;

    public class DeleteCustomerCommandHandler(ICustomerRepository customers)
        : IRequestHandler<DeleteCustomerCommand>
    {
        public async Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = Ensure.Found(
                await customers.GetByIdAsync(new CustomerId(request.Id), cancellationToken), "Customer");

            await customers.RemoveAsync(customer, cancellationToken);
        }
    }
}
