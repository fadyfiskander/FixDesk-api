using FixDesk.Application.Settings.Contracts;
using FixDesk.Application.Settings.Dtos;
using MediatR;

namespace FixDesk.Application.Settings.Queries
{
    // The single settings row (null before the first save).
    public record GetShopSettingsQuery : IRequest<ShopSettingsDto?>;

    public class GetShopSettingsQueryHandler(IShopSettingsQueryRepository settings)
        : IRequestHandler<GetShopSettingsQuery, ShopSettingsDto?>
    {
        public Task<ShopSettingsDto?> Handle(GetShopSettingsQuery request, CancellationToken cancellationToken) =>
            settings.GetAsync(cancellationToken);
    }
}
