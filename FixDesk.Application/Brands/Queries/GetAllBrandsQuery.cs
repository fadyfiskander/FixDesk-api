using FixDesk.Application.Brands.Contracts;
using FixDesk.Application.Brands.Dtos;
using MediatR;

namespace FixDesk.Application.Brands.Queries
{
    // All entries including deactivated ones (management screens).
    public record GetAllBrandsQuery : IRequest<IReadOnlyList<BrandDto>>;

    public class GetAllBrandsQueryHandler(IBrandQueryRepository brands)
        : IRequestHandler<GetAllBrandsQuery, IReadOnlyList<BrandDto>>
    {
        public Task<IReadOnlyList<BrandDto>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken) =>
            brands.GetAllAsync(cancellationToken);
    }
}
