
using FixDesk.Application.Common.DTOs;
using FixDesk.Application.Common.Interfaces;
using System.Text;
using System.Text.Json;

namespace FixDesk.Infrastructure.Services;

internal sealed class SettingsService : ISettingsService
{
    private readonly string _settingsPath;

    // يمنع تعارض القراءة والكتابة بين نسخ الخدمة داخل نفس التطبيق.
    private static readonly SemaphoreSlim _lock = new(1, 1);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public SettingsService()
    {
        _settingsPath = Initialize();
    }

    private static string Initialize()
    {
        var location = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        var appFolder = Path.Combine(location, "FixDesk");

        Directory.CreateDirectory(appFolder);

        return Path.Combine(appFolder, "settings.json");
    }

    public async Task<ShopSettings> GetSettingsAsync(
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);

        try
        {
            // أول تشغيل: إنشاء إعدادات افتراضية وحفظها.
            if (!File.Exists(_settingsPath))
            {
                var defaultSettings = CreateDefaultSettings();

                await SaveAsync(defaultSettings, cancellationToken);

                return defaultSettings;
            }

            var json = await File.ReadAllTextAsync(
                _settingsPath,
                cancellationToken);

            var settings = JsonSerializer.Deserialize<ShopSettings>(
                json,
                JsonOptions);

            if (settings is null)
                throw new InvalidDataException(
                    "Settings file does not contain valid settings.");

            Validate(settings);

            return settings;
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException(
                $"The settings file contains invalid JSON: {_settingsPath}",
                ex);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateSettingsAsync(
        ShopSettings settings,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Validate(settings);

        await _lock.WaitAsync(cancellationToken);

        try
        {
            await SaveAsync(settings, cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task SaveAsync(
        ShopSettings settings,
        CancellationToken cancellationToken)
    {
        Validate(settings);

        var json = JsonSerializer.Serialize(settings, JsonOptions);

        var tempPath = _settingsPath + ".tmp";

        try
        {
            await File.WriteAllTextAsync(
                tempPath,
                json,
                Encoding.UTF8,
                cancellationToken);

            File.Move(
                tempPath,
                _settingsPath,
                overwrite: true);
        }
        finally
        {
            // تنظيف الملف المؤقت لو حصل خطأ أثناء الحفظ.
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }

    public async Task<ShopSettings> CreateDefaultAsync()
        => CreateDefaultSettings();

    private static ShopSettings CreateDefaultSettings()
    {
        return new ShopSettings(
            ShopName: "محل جديد",
            PhoneNumber: null,
            Address: null,
            UpdateAt: DateTime.UtcNow,
            Inspection: new InspectionSettings(
                IsEnabled: false,
                DefaultFeeInCents: 0));
    }

    private static void Validate(ShopSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.ShopName))
            throw new ArgumentException("Shop name is required.");

        if (settings.Inspection is null)
            throw new ArgumentException("Inspection settings are required.");

        if (settings.Inspection.DefaultFeeInCents < 0)
            throw new ArgumentException(
                "Default inspection fee cannot be negative.");
    }
}
