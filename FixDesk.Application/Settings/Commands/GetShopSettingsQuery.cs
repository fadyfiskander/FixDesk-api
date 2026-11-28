
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.Settings.Dtos;
using MediatR;

namespace FixDesk.Application.Settings.Queries;

public sealed record GetShopSettingsQuery : IRequest<ShopSettingsDto>;

// This breaks CQRS because it creates a default value if one isn't found.
public sealed class GetShopSettingsQueryHandler(
    ISettingsService settings)
    : IRequestHandler<GetShopSettingsQuery, ShopSettingsDto>
{
    public async Task<ShopSettingsDto> Handle(
        GetShopSettingsQuery request,
        CancellationToken cancellationToken)
    {
        var currentSettings = await settings.GetSettingsAsync(
            cancellationToken);

        return new ShopSettingsDto(
            currentSettings.ShopName,
            currentSettings.PhoneNumber,
            currentSettings.Address,
            currentSettings.Inspection.IsEnabled,
            currentSettings.Inspection.DefaultFeeInCents,
            currentSettings.UpdateAt);
    }
}