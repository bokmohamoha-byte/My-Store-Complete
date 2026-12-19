using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Infrastructure;
using SupermarketPos.Wpf.Localization;
using SupermarketPos.Wpf.Common;
using SupermarketPos.Wpf.ViewModels;

namespace SupermarketPos.Wpf;

public partial class App : System.Windows.Application
{
	private IServiceProvider _provider;

	private IServiceScope _scope;

	private CancellationTokenSource? _snapshotCancellation;

	private Task? _snapshotTask;

	protected override async void OnStartup(StartupEventArgs e)
	{
		WriteStartupLog($"Startup event reached. OS={Environment.OSVersion}; Runtime={Environment.Version}; 64-bit OS={Environment.Is64BitOperatingSystem}.");
		base.OnStartup(e);
		base.DispatcherUnhandledException += OnUnhandledException;
		AppDomain.CurrentDomain.UnhandledException += (_, eventArgs) =>
			WriteStartupLog($"Fatal unhandled exception: {eventArgs.ExceptionObject}");
		try
		{
			bool activated = LicenseStore.IsActivated();
			WriteStartupLog($"License check completed. Activated={activated}.");
			if (!activated && new LicenseActivationWindow().ShowDialog() != true)
			{
				WriteStartupLog("Activation window closed without activation.");
				Shutdown(2);
				return;
			}
		}
		catch (Exception exception)
		{
			WriteStartupLog($"Activation startup failed: {exception}");
			MessageBox.Show($"Activation check failed:\n{exception.Message}", "My Store", MessageBoxButton.OK, MessageBoxImage.Error);
			Shutdown(2);
			return;
		}

		WriteStartupLog("Building services.");
		ServiceCollection services = new ServiceCollection();
		services.AddPos();
		string hostUrl = Environment.GetEnvironmentVariable("POS_HOST_URL");
		string hostToken = Environment.GetEnvironmentVariable("POS_HOST_TOKEN");
		if (!string.IsNullOrWhiteSpace(hostUrl) || !string.IsNullOrWhiteSpace(hostToken))
		{
			if (string.IsNullOrWhiteSpace(hostUrl) || string.IsNullOrWhiteSpace(hostToken))
			{
				MessageBox.Show("Both POS_HOST_URL and POS_HOST_TOKEN must be configured for LAN client mode.", "My Store", MessageBoxButton.OK, MessageBoxImage.Error);
				Shutdown(1);
				return;
			}

			string backupPath = Path.Combine(
				Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
				"SupermarketPos",
				"host-backup.db");
			string backupToken = Environment.GetEnvironmentVariable("POS_BACKUP_TOKEN");
			services.AddSingleton<ILanPosClient>(_ => new LanPosHttpClient(hostUrl, hostToken, backupToken));
			if (!string.IsNullOrWhiteSpace(backupToken))
			{
				services.AddSingleton(provider => new LanSnapshotWorker(
					provider.GetRequiredService<ILanPosClient>(),
					backupPath));
				services.AddSingleton<LanHostPromotionService>();
			}
		}
		RegisterViewModels(services);
		ServiceProvider provider = services.BuildServiceProvider();
		_scope = provider.CreateScope();
		_provider = _scope.ServiceProvider;
		try
		{
			await DependencyInjection.InitializeDatabaseAsync(_provider);
			WriteStartupLog("Database initialization completed.");
			AppSettings appSettings = await _provider.GetRequiredService<ISettingsRepository>().GetAsync();
			LocalizationManager.Instance.SetLanguage(appSettings.Language);
			LanSnapshotWorker? snapshotWorker = _provider.GetService<LanSnapshotWorker>();
			if (snapshotWorker is not null)
			{
				_snapshotCancellation = new CancellationTokenSource();
				_snapshotTask = snapshotWorker.RunAsync(_snapshotCancellation.Token);
			}
			MainWindow requiredService = _provider.GetRequiredService<MainWindow>();
			requiredService.DataContext = _provider.GetRequiredService<MainViewModel>();
			requiredService.Show();
			WriteStartupLog("Main window shown.");
		}
		catch (Exception value)
		{
			WriteStartupLog($"Application startup failed: {value}");
			MessageBox.Show($"خطأ في التشغيل / Startup error:\n{value}", "My Store", MessageBoxButton.OK, MessageBoxImage.Hand);
			Shutdown(1);
		}
	}

	private static void RegisterViewModels(IServiceCollection services)
	{
		services.AddSingleton<MainWindow>();
		services.AddSingleton<MainViewModel>();
		services.AddSingleton<LoginViewModel>();
		services.AddTransient<DashboardViewModel>();
		services.AddTransient<PosViewModel>();
		services.AddTransient<ProductsViewModel>();
		services.AddTransient<ReportsViewModel>();
		services.AddTransient<SettingsViewModel>();
	}

	private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		WriteStartupLog($"Dispatcher exception: {e.Exception}");
		MessageBox.Show(e.Exception.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
		e.Handled = true;
	}

	private static void WriteStartupLog(string message)
	{
		try
		{
			string directory = Path.Combine(
				Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
				"MyStore");
			Directory.CreateDirectory(directory);
			File.AppendAllText(Path.Combine(directory, "startup.log"),
				$"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
		}
		catch (Exception exception)
		{
			MessageBox.Show($"Could not write My Store startup log:\n{exception.Message}", "My Store diagnostics",
				MessageBoxButton.OK, MessageBoxImage.Warning);
		}
	}

	protected override void OnExit(ExitEventArgs e)
	{
		WriteStartupLog($"Application exit. Code={e.ApplicationExitCode}.");
		_snapshotCancellation?.Cancel();
		_scope?.Dispose();
		base.OnExit(e);
	}
}
