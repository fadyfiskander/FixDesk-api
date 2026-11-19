using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Brands;
using FixDesk.Domain.Brands.Repositories;
using MediatR;

namespace FixDesk.Application.Brands.Commands
{
    public record CreateBrandCommand(string Name) : ICommand<Guid>;

    public class CreateBrandCommandHandler(IBrandRepository brands)
        : IRequestHandler<CreateBrandCommand, Guid>
    {
        public async Task<Guid> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
        {
            var brand = Brand.Create(request.Name);
            await brands.AddAsync(brand, cancellationToken);
            return brand.Id.Value;
        }
    }
}
