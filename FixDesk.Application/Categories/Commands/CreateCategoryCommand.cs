using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Categories;
using FixDesk.Domain.Categories.Repositories;
using MediatR;

namespace FixDesk.Application.Categories.Commands
{
    public record CreateCategoryCommand(string Name) : ICommand<Guid>;

    public class CreateCategoryCommandHandler(ICategoryRepository categories)
        : IRequestHandler<CreateCategoryCommand, Guid>
    {
        public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = Category.Create(request.Name);
            await categories.AddAsync(category, cancellationToken);
            return category.Id.Value;
        }
    }
}
