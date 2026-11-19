using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Customers;
using FixDesk.Domain.Customers.Repositories;
using MediatR;

namespace FixDesk.Application.Customers.Commands
{
    public record RestoreCustomerCommand(Guid Id) : ICommand;

    public class RestoreCustomerCommandHandler(ICustomerRepository customers)
        : IRequestHandler<RestoreCustomerCommand>
    {
        public async Task Handle(RestoreCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = Ensure.Found(
                await customers.GetByIdAsync(new CustomerId(request.Id), cancellationToken), "Customer");

            customer.Restore();
            await customers.UpdateAsync(customer, cancellationToken);
        }
    }
}
