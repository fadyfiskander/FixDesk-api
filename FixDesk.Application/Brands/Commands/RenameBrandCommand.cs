using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Brands;
using FixDesk.Domain.Brands.Repositories;
using MediatR;

namespace FixDesk.Application.Brands.Commands
{
    public record RenameBrandCommand(Guid Id, string Name) : ICommand;

    public class RenameBrandCommandHandler(IBrandRepository brands)
        : IRequestHandler<RenameBrandCommand>
    {
        public async Task Handle(RenameBrandCommand request, CancellationToken cancellationToken)
        {
            var brand = Ensure.Found(
                await brands.GetByIdAsync(new BrandId(request.Id), cancellationToken), "Brand");

            brand.Rename(request.Name);
            await brands.UpdateAsync(brand, cancellationToken);
        }
    }
}
