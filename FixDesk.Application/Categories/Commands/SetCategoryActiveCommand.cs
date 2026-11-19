using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Categories;
using FixDesk.Domain.Categories.Repositories;
using MediatR;

namespace FixDesk.Application.Categories.Commands
{
    // Lookup entries never get deleted; they switch on/off (IsActive).
    public record SetCategoryActiveCommand(Guid Id, bool IsActive) : ICommand;

    public class SetCategoryActiveCommandHandler(ICategoryRepository categories)
        : IRequestHandler<SetCategoryActiveCommand>
    {
        public async Task Handle(SetCategoryActiveCommand request, CancellationToken cancellationToken)
        {
            var category = Ensure.Found(
                await categories.GetByIdAsync(new CategoryId(request.Id), cancellationToken), "Category");

            if (request.IsActive) category.Activate();
            else category.Deactivate();

            await categories.UpdateAsync(category, cancellationToken);
        }
    }
}
