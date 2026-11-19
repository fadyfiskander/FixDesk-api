using FixDesk.Application.Customers.Contracts;
using FixDesk.Application.Customers.Dtos;
using MediatR;

namespace FixDesk.Application.Customers.Queries
{
    // Matches name and both phone numbers (case-insensitive LIKE).
    public record SearchCustomersQuery(string Term) : IRequest<IReadOnlyList<CustomerSummaryDto>>;

    public class SearchCustomersQueryHandler(ICustomerQueryRepository customers)
        : IRequestHandler<SearchCustomersQuery, IReadOnlyList<CustomerSummaryDto>>
    {
        public Task<IReadOnlyList<CustomerSummaryDto>> Handle(SearchCustomersQuery request, CancellationToken cancellationToken) =>
            customers.SearchAsync(request.Term, cancellationToken);
    }
}
