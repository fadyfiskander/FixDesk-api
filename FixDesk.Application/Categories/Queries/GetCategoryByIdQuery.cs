using FixDesk.Application.Categories.Contracts;
using FixDesk.Application.Categories.Dtos;
using MediatR;

namespace FixDesk.Application.Categories.Queries
{
    public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryDto?>;

    public class GetCategoryByIdQueryHandler(ICategoryQueryRepository categories)
        : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
    {
        public Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken) =>
            categories.GetByIdAsync(request.Id, cancellationToken);
    }
}
