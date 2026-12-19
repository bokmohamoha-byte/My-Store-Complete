using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Wpf.Common;
using SupermarketPos.Wpf.Localization;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
	private readonly ISettingsRepository _settings;

	private readonly LanSnapshotWorker? _snapshots;

	private readonly LanHostPromotionService? _hostPromotion;

	private string _backupStatus = "Waiting for first host snapshot.";

	[ObservableProperty]
	private string _storeName = string.Empty;

	[ObservableProperty]
	private string _storeAddress = string.Empty;

	[ObservableProperty]
	private string _language = "ar";

	[ObservableProperty]
	private string _lowStockThreshold = "5";

	[ObservableProperty]
	private bool _openDrawerAfterCashSale;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? saveCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? promoteHostCommand;

	public string[] Languages { get; } = new string[3] { "ar", "fr", "en" };

	public bool IsLanClient => _snapshots is not null && _hostPromotion is not null;

	public string BackupStatus
	{
		get => _backupStatus;
		private set
		{
			if (_backupStatus != value)
			{
				_backupStatus = value;
				OnPropertyChanged(nameof(BackupStatus));
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StoreName
	{
		get
		{
			return _storeName;
		}
		[MemberNotNull("_storeName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_storeName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StoreName);
				_storeName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StoreName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StoreAddress
	{
		get
		{
			return _storeAddress;
		}
		[MemberNotNull("_storeAddress")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_storeAddress, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StoreAddress);
				_storeAddress = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StoreAddress);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Language
	{
		get
		{
			return _language;
		}
		[MemberNotNull("_language")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_language, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Language);
				_language = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Language);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LowStockThreshold
	{
		get
		{
			return _lowStockThreshold;
		}
		[MemberNotNull("_lowStockThreshold")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_lowStockThreshold, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LowStockThreshold);
				_lowStockThreshold = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LowStockThreshold);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool OpenDrawerAfterCashSale
	{
		get
		{
			return _openDrawerAfterCashSale;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_openDrawerAfterCashSale, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OpenDrawerAfterCashSale);
				_openDrawerAfterCashSale = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OpenDrawerAfterCashSale);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SaveCommand => saveCommand ?? (saveCommand = new AsyncRelayCommand(SaveAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand PromoteHostCommand => promoteHostCommand ?? (promoteHostCommand = new AsyncRelayCommand(PromoteHostAsync));

	public SettingsViewModel(ISettingsRepository settings, LanSnapshotWorker? snapshots = null, LanHostPromotionService? hostPromotion = null)
	{
		_settings = settings;
		_snapshots = snapshots;
		_hostPromotion = hostPromotion;
	}

	public async Task LoadAsync()
	{
		AppSettings appSettings = await _settings.GetAsync();
		StoreName = appSettings.StoreName;
		StoreAddress = appSettings.StoreAddress;
		Language = appSettings.Language;
		LowStockThreshold = appSettings.LowStockThreshold.ToString("0.###", CultureInfo.InvariantCulture);
		OpenDrawerAfterCashSale = CashDrawerPreferences.Read().OpenAfterCashSale;
		if (_snapshots is not null)
		{
			BackupStatus = File.Exists(_snapshots.SnapshotPath)
				? $"Last host snapshot: {File.GetLastWriteTime(_snapshots.SnapshotPath):G}"
				: _snapshots.Status;
		}
	}

	[RelayCommand]
	private async Task PromoteHostAsync()
	{
		if (_snapshots is null || _hostPromotion is null)
		{
			return;
		}

		if (!File.Exists(_snapshots.SnapshotPath))
		{
			MessageBox.Show("No host snapshot has been downloaded to this computer yet.", "My Store", MessageBoxButton.OK, MessageBoxImage.Warning);
			return;
		}

		DateTime snapshotTime = File.GetLastWriteTime(_snapshots.SnapshotPath);
		MessageBoxResult confirmation = MessageBox.Show(
			$"The last backup is from {snapshotTime:G}. Confirm that the old host computer is powered off. Data entered after this backup may be missing. Continue promoting this PC?",
			"My Store host promotion",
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
				$"This PC is now the host at {newHostUrl}. Restart this app and update POS_HOST_URL on the other register PCs.",
				"My Store",
				MessageBoxButton.OK,
				MessageBoxImage.Information);
		}
		catch (Exception exception)
		{
			MessageBox.Show(exception.Message, "My Store", MessageBoxButton.OK, MessageBoxImage.Error);
		}
	}

	[RelayCommand]
	private async Task SaveAsync()
	{
		_ = 1;
		try
		{
			decimal threshold = decimal.Parse(LowStockThreshold.Replace(',', '.'), CultureInfo.InvariantCulture);
			AppSettings appSettings = await _settings.GetAsync();
			appSettings.Update(StoreName, StoreAddress, Language, threshold, new decimal[1]);
			await _settings.SaveAsync(appSettings);
			CashDrawerPreferences.Write(new CashDrawerPreferences(OpenDrawerAfterCashSale));
			LocalizationManager.Instance.SetLanguage(Language);
			MessageBox.Show(LocalizationManager.Instance["Settings_Saved"], LocalizationManager.Instance["Common_Success"], MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}
}
