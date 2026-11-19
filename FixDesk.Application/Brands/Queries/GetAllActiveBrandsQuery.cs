using FixDesk.Application.Brands.Contracts;
using FixDesk.Application.Brands.Dtos;
using MediatR;

namespace FixDesk.Application.Brands.Queries
{
    // Active only (dropdowns on the data-entry screens).
    public record GetAllActiveBrandsQuery : IRequest<IReadOnlyList<BrandDto>>;

    public class GetAllActiveBrandsQueryHandler(IBrandQueryRepository brands)
        : IRequestHandler<GetAllActiveBrandsQuery, IReadOnlyList<BrandDto>>
    {
        public Task<IReadOnlyList<BrandDto>> Handle(GetAllActiveBrandsQuery request, CancellationToken cancellationToken) =>
            brands.GetAllActiveAsync(cancellationToken);
    }
}
