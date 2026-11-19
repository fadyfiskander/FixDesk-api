using FixDesk.Application.Customers.Contracts;
using FixDesk.Application.Customers.Dtos;
using MediatR;

namespace FixDesk.Application.Customers.Queries
{
    public record GetAllCustomersQuery : IRequest<IReadOnlyList<CustomerDto>>;

    public class GetAllCustomersQueryHandler(ICustomerQueryRepository customers)
        : IRequestHandler<GetAllCustomersQuery, IReadOnlyList<CustomerDto>>
    {
        public Task<IReadOnlyList<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken) =>
            customers.GetAllAsync(cancellationToken);
    }
}
