using System.Globalization;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Wpf.Common;
using SupermarketPos.Wpf.Localization;

namespace SupermarketPos.Wpf.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsRepository _settings;
    private readonly LanSnapshotWorker? _snapshots;
    private readonly LanHostPromotionService? _hostPromotion;

    public SettingsViewModel(
        ISettingsRepository settings,
        LanSnapshotWorker? snapshots = null,
        LanHostPromotionService? hostPromotion = null)
    {
        _settings = settings;
        _snapshots = snapshots;
        _hostPromotion = hostPromotion;
        CanPromoteToHost = snapshots is not null && hostPromotion is not null;
    }

    [ObservableProperty] private string _storeName = string.Empty;
    [ObservableProperty] private string _storeAddress = string.Empty;
    [ObservableProperty] private string _language = "tr";
    [ObservableProperty] private string _lowStockThreshold = "5";
    [ObservableProperty] private string _vatRatesCsv = "0.01,0.10,0.20";
    [ObservableProperty] private string _hostSnapshotStatus = "LAN standby is not configured.";
    [ObservableProperty] private bool _canPromoteToHost;

    public string[] Languages { get; } = { "tr", "en" };

    public async Task LoadAsync()
    {
        var s = await _settings.GetAsync();
        StoreName = s.StoreName;
        StoreAddress = s.StoreAddress;
        Language = s.Language;
        LowStockThreshold = s.LowStockThreshold.ToString("0.###", CultureInfo.InvariantCulture);
        VatRatesCsv = s.VatRatesCsv;
        if (_snapshots is not null)
        {
            HostSnapshotStatus = _snapshots.Status;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            var threshold = decimal.Parse(LowStockThreshold.Replace(',', '.'), CultureInfo.InvariantCulture);
            var rates = VatRatesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(r => decimal.Parse(r, CultureInfo.InvariantCulture))
                .ToList();

            var s = await _settings.GetAsync();
            s.Update(StoreName, StoreAddress, Language, threshold, rates);
            await _settings.SaveAsync(s);

            LocalizationManager.Instance.SetLanguage(Language);

            MessageBox.Show(LocalizationManager.Instance["Settings_Saved"],
                LocalizationManager.Instance["Common_Success"], MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private async Task PromoteToHostAsync()
    {
        if (_snapshots is null || _hostPromotion is null)
        {
            return;
        }

        MessageBoxResult confirmation = MessageBox.Show(
            "Promote this PC only after confirming the old host is powered off. Continue?",
            "Promote LAN host",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (confirmation != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            string hostUrl = Environment.GetEnvironmentVariable("POS_HOST_URL")
                ?? throw new InvalidOperationException("POS_HOST_URL is not configured.");
            string token = Environment.GetEnvironmentVariable("POS_HOST_TOKEN")
                ?? throw new InvalidOperationException("POS_HOST_TOKEN is not configured.");
            string backupToken = Environment.GetEnvironmentVariable("POS_BACKUP_TOKEN")
                ?? throw new InvalidOperationException("POS_BACKUP_TOKEN is not configured on this standby register.");
            string hostExecutable = Environment.GetEnvironmentVariable("POS_LAN_HOST_EXECUTABLE")
                ?? Path.Combine(AppContext.BaseDirectory, "LanHost", "SupermarketPos.LanHost.exe");

            string newHostUrl = await _hostPromotion.PromoteAsync(
                _snapshots.SnapshotPath,
                hostUrl,
                token,
                backupToken,
                hostExecutable);
            Environment.SetEnvironmentVariable("POS_HOST_URL", newHostUrl, EnvironmentVariableTarget.User);
            Environment.SetEnvironmentVariable("POS_HOST_URL", newHostUrl, EnvironmentVariableTarget.Process);
            MessageBox.Show(
                $"This PC is now the host at {newHostUrl}. Restart this app and update POS_HOST_URL on the other registers.",
                "Supermarket POS",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, LocalizationManager.Instance["Common_Error"],
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
