using FixDesk.Application.Categories.Contracts;
using FixDesk.Application.Categories.Dtos;
using MediatR;

namespace FixDesk.Application.Categories.Queries
{
    // Active only (dropdowns on the data-entry screens).
    public record GetAllActiveCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;

    public class GetAllActiveCategoriesQueryHandler(ICategoryQueryRepository categories)
        : IRequestHandler<GetAllActiveCategoriesQuery, IReadOnlyList<CategoryDto>>
    {
        public Task<IReadOnlyList<CategoryDto>> Handle(GetAllActiveCategoriesQuery request, CancellationToken cancellationToken) =>
            categories.GetAllActiveAsync(cancellationToken);
    }
}
