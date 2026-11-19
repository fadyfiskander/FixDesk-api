using FixDesk.Application.Brands.Contracts;
using FixDesk.Application.Brands.Dtos;
using MediatR;

namespace FixDesk.Application.Brands.Queries
{
    public record GetBrandByIdQuery(Guid Id) : IRequest<BrandDto?>;

    public class GetBrandByIdQueryHandler(IBrandQueryRepository brands)
        : IRequestHandler<GetBrandByIdQuery, BrandDto?>
    {
        public Task<BrandDto?> Handle(GetBrandByIdQuery request, CancellationToken cancellationToken) =>
            brands.GetByIdAsync(request.Id, cancellationToken);
    }
}
