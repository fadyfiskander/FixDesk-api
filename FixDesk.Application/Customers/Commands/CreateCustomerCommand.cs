using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Customers;
using FixDesk.Domain.Customers.Repositories;
using MediatR;

namespace FixDesk.Application.Customers.Commands
{
    public record CreateCustomerCommand(
        string Name,
        string PhoneNumber,
        string? SecondaryPhoneNumber = null,
        string? Email = null,
        string? Address = null,
        string? Notes = null) : ICommand<Guid>;

    public class CreateCustomerCommandHandler(ICustomerRepository customers)
        : IRequestHandler<CreateCustomerCommand, Guid>
    {
        public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = Customer.Create(
                request.Name,
                request.PhoneNumber,
                request.SecondaryPhoneNumber,
                request.Email,
                request.Address,
                request.Notes);

            await customers.AddAsync(customer, cancellationToken);
            return customer.Id.Value;
        }
    }
}
