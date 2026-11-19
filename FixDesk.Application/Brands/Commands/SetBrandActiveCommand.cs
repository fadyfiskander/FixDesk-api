using FixDesk.Application.Common;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Brands;
using FixDesk.Domain.Brands.Repositories;
using MediatR;

namespace FixDesk.Application.Brands.Commands
{
    // Lookup entries never get deleted; they switch on/off (IsActive).
    public record SetBrandActiveCommand(Guid Id, bool IsActive) : ICommand;

    public class SetBrandActiveCommandHandler(IBrandRepository brands)
        : IRequestHandler<SetBrandActiveCommand>
    {
        public async Task Handle(SetBrandActiveCommand request, CancellationToken cancellationToken)
        {
            var brand = Ensure.Found(
                await brands.GetByIdAsync(new BrandId(request.Id), cancellationToken), "Brand");

            if (request.IsActive) brand.Activate();
            else brand.Deactivate();

            await brands.UpdateAsync(brand, cancellationToken);
        }
    }
}
