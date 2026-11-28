
using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.DTOs;
using FixDesk.Application.Common.Interfaces;
using MediatR;

namespace FixDesk.Application.Settings.Commands;

public sealed record SaveShopSettingsCommand(
    string ShopName,
    string? PhoneNumber = null,
    string? Address = null,
    bool InspectionFeeEnabled = false,
    int? DefaultInspectionFeeInCents = null) : ICommand;

public sealed class SaveShopSettingsCommandHandler(
    ISettingsService settings)
    : IRequestHandler<SaveShopSettingsCommand>
{
    public async Task Handle(
        SaveShopSettingsCommand request,
        CancellationToken cancellationToken)
    {
        var shopSettings = new ShopSettings(
            ShopName: request.ShopName,
            PhoneNumber: request.PhoneNumber,
            Address: request.Address,
            UpdateAt: DateTime.UtcNow,
            Inspection: new InspectionSettings(
                IsEnabled: request.InspectionFeeEnabled,
                DefaultFeeInCents: request.DefaultInspectionFeeInCents ?? 500));

        await settings.UpdateSettingsAsync(
            shopSettings,
            cancellationToken);
    }
}