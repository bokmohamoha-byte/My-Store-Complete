using System.IO;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using SupermarketPos.Infrastructure;
using SupermarketPos.Wpf.Localization;
using SupermarketPos.Wpf.ViewModels;

namespace SupermarketPos.Wpf;

public partial class App : System.Windows.Application
{
    private IServiceProvider _provider = null!;
    private IServiceScope _scope = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        DispatcherUnhandledException += OnUnhandledException;
        WriteStartupLog("Startup event reached.");
        try
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            services.AddPos();
            RegisterViewModels(services);

            var root = services.BuildServiceProvider();
            _scope = root.CreateScope();
            _provider = _scope.ServiceProvider;

            WriteStartupLog("Initializing database.");
            await DependencyInjection.InitializeDatabaseAsync(_provider);

            var settings = _provider.GetRequiredService<SupermarketPos.Application.Abstractions.ISettingsRepository>();
            var current = await settings.GetAsync();
            LocalizationManager.Instance.SetLanguage(current.Language);

            var window = _provider.GetRequiredService<MainWindow>();
            window.DataContext = _provider.GetRequiredService<MainViewModel>();
            window.Show();
            WriteStartupLog("Main window shown.");
        }
        catch (Exception ex)
        {
            WriteStartupLog($"Startup failed: {ex}");
            MessageBox.Show($"Başlatma hatası / Startup error:\n{ex}", "Supermarket POS",
                MessageBoxButton.OK, MessageBoxImage.Error);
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
        MessageBox.Show(e.Exception.ToString(), LocalizationManager.Instance["Common_Error"],
            MessageBoxButton.OK, MessageBoxImage.Warning);
        e.Handled = true;
    }

    private static void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        WriteStartupLog($"Fatal unhandled exception. IsTerminating={e.IsTerminating}: {e.ExceptionObject}");
    }

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        WriteStartupLog($"Unobserved task exception: {e.Exception}");
    }

    private static void WriteStartupLog(string message)
    {
        try
        {
            var directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MyStore");
            Directory.CreateDirectory(directory);
            File.AppendAllText(
                Path.Combine(directory, "startup.log"),
                $"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
        }
        catch
        {
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        try
        {
            _scope?.Dispose();
        }
        catch (Exception ex)
        {
            WriteStartupLog($"Shutdown failed: {ex}");
        }

        base.OnExit(e);
    }
}
