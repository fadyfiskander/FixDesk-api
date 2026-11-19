using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Customers;
using FixDesk.Domain.Customers.Repositories;
using MediatR;

namespace FixDesk.Application.Customers.Commands
{
    public record UpdateCustomerCommand(
        Guid Id,
        string Name,
        string PhoneNumber,
        string? SecondaryPhoneNumber = null,
        string? Email = null,
        string? Address = null,
        string? Notes = null) : ICommand;

    public class UpdateCustomerCommandHandler(ICustomerRepository customers)
        : IRequestHandler<UpdateCustomerCommand>
    {
        public async Task Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = Ensure.Found(
                await customers.GetByIdAsync(new CustomerId(request.Id), cancellationToken), "Customer");

            customer.UpdateName(request.Name);
            customer.UpdatePhoneNumber(request.PhoneNumber);
            customer.UpdateSecondaryPhoneNumber(request.SecondaryPhoneNumber);
            customer.UpdateEmail(request.Email);
            customer.UpdateAddress(request.Address);
            customer.UpdateNotes(request.Notes);

            await customers.UpdateAsync(customer, cancellationToken);
        }
    }
}
