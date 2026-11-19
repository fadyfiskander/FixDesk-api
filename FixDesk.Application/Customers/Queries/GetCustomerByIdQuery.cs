using FixDesk.Application.Customers.Contracts;
using FixDesk.Application.Customers.Dtos;
using MediatR;

namespace FixDesk.Application.Customers.Queries
{
    public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;

    public class GetCustomerByIdQueryHandler(ICustomerQueryRepository customers)
        : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
    {
        public Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken) =>
            customers.GetByIdAsync(request.Id, cancellationToken);
    }
}
