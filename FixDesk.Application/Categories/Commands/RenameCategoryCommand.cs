using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Categories;
using FixDesk.Domain.Categories.Repositories;
using MediatR;

namespace FixDesk.Application.Categories.Commands
{
    public record RenameCategoryCommand(Guid Id, string Name) : ICommand;

    public class RenameCategoryCommandHandler(ICategoryRepository categories)
        : IRequestHandler<RenameCategoryCommand>
    {
        public async Task Handle(RenameCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = Ensure.Found(
                await categories.GetByIdAsync(new CategoryId(request.Id), cancellationToken), "Category");

            category.Rename(request.Name);
            await categories.UpdateAsync(category, cancellationToken);
        }
    }
}
