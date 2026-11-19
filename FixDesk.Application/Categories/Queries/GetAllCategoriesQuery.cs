using FixDesk.Application.Categories.Contracts;
using FixDesk.Application.Categories.Dtos;
using MediatR;

namespace FixDesk.Application.Categories.Queries
{
    // All entries including deactivated ones (management screens).
    public record GetAllCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;

    public class GetAllCategoriesQueryHandler(ICategoryQueryRepository categories)
        : IRequestHandler<GetAllCategoriesQuery, IReadOnlyList<CategoryDto>>
    {
        public Task<IReadOnlyList<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken) =>
            categories.GetAllAsync(cancellationToken);
    }
}
