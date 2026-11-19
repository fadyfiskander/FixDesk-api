using FixDesk.Application.Common.Abstractions;
using FixDesk.Domain.Settings;
using FixDesk.Domain.Settings.Repositories;
using MediatR;

namespace FixDesk.Application.Settings.Commands
{
    // Single row: first save inserts, every later save updates in place.
    public record SaveShopSettingsCommand(
        string ShopName,
        string? PhoneNumber = null,
        string? Address = null,
        bool InspectionFeeEnabled = false,
        long? DefaultInspectionFeeInCents = null,
        Guid? UpdatedByUserId = null) : ICommand;

    public class SaveShopSettingsCommandHandler(IShopSettingsRepository settings)
        : IRequestHandler<SaveShopSettingsCommand>
    {
        public async Task Handle(SaveShopSettingsCommand request, CancellationToken cancellationToken)
        {
            var shopSettings = await settings.GetByIdAsync(ShopSettings.SingleRowId, cancellationToken);
            var isNew = shopSettings is null;

            // New values are applied while the entity is still untracked/attached;
            // the tracked state is decided after, so a new row stays Added (never Modified-into-nothing).
            if (isNew)
                shopSettings = ShopSettings.CreateDefault(request.ShopName);

            shopSettings!.Update(
                request.ShopName,
                request.PhoneNumber,
                request.Address,
                request.InspectionFeeEnabled,
                request.DefaultInspectionFeeInCents,
                request.UpdatedByUserId,
                DateTime.UtcNow);

            if (isNew)
                await settings.AddAsync(shopSettings, cancellationToken);
            else
                await settings.UpdateAsync(shopSettings, cancellationToken);
        }
    }
}
