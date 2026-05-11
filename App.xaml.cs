using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using XYF.RestaurantOS.Authentication;
using XYF.RestaurantOS.Data;
using XYF.RestaurantOS.Interfaces;
using XYF.RestaurantOS.Models;
using XYF.RestaurantOS.Navigation;
using XYF.RestaurantOS.Notifications;
using XYF.RestaurantOS.Realtime;
using XYF.RestaurantOS.Repositories;
using XYF.RestaurantOS.Services;
using XYF.RestaurantOS.Validation;
using XYF.RestaurantOS.ViewModels;
using XYF.RestaurantOS.Views;

namespace XYF.RestaurantOS;

public partial class App : Application
{
    private IHost? _host;
    private ILogger<App>? _logger;

    public static IServiceProvider Services => ((App)Current)._host?.Services
        ?? throw new InvalidOperationException("Application host has not been initialized.");

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        DispatcherUnhandledException += (_, args) =>
        {
            _logger?.LogError(args.Exception, "Unhandled dispatcher exception.");
            args.Handled = true;
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            _logger?.LogCritical(args.ExceptionObject as Exception, "Unhandled application domain exception.");
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            _logger?.LogError(args.Exception, "Unobserved background task exception.");
            args.SetObserved();
        };

        try
        {
            _host = Host.CreateDefaultBuilder(e.Args)
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddDebug();
                    logging.AddConsole();
                    logging.AddProvider(new FileAppLoggerProvider());
                })
                .ConfigureServices(RegisterServices)
                .Build();

            _logger = Services.GetRequiredService<ILogger<App>>();
            _logger.LogInformation("XYF Restaurant OS startup started.");

            await _host.StartAsync();
            using var startupDataTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            await Services.GetRequiredService<IRestaurantDataService>().InitializeAsync(startupDataTimeout.Token);

            var sessionService = Services.GetRequiredService<ISessionService>();
            sessionService.End();
            ShowLogin();
            _ = CompleteStartupWarmupAsync();
        }
        catch (Exception ex)
        {
            _logger?.LogCritical(ex, "Startup failed before the shell could be shown.");
            MessageBox.Show($"XYF could not start cleanly: {ex.Message}", "XYF Restaurant OS", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    internal static void ShowShell()
    {
        Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        var shell = Services.GetRequiredService<ShellWindow>();
        Current.MainWindow = shell;
        shell.Show();
        Current.ShutdownMode = ShutdownMode.OnLastWindowClose;
    }

    internal static void ShowLogin()
    {
        Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        var login = Services.GetRequiredService<LoginWindow>();
        Current.MainWindow = login;
        login.Show();
        Current.ShutdownMode = ShutdownMode.OnLastWindowClose;
    }

    private async Task CompleteStartupWarmupAsync()
    {
        if (_host is null)
        {
            return;
        }

        try
        {
            _logger?.LogInformation("Starting background database warmup.");
            await Services.GetRequiredService<DatabaseBootstrapper>().InitializeAsync();
            await Services.GetRequiredService<IRestaurantDataService>().InitializeAsync();
            _logger?.LogInformation("Background database warmup completed.");
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Background database warmup failed. Continuing with local fallback data.");
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            try
            {
                await _host.StopAsync(TimeSpan.FromSeconds(2));
                _host.Dispose();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Host shutdown failed.");
            }
        }

        base.OnExit(e);
    }

    private static void RegisterServices(HostBuilderContext context, IServiceCollection services)
    {
        var connectionString = context.Configuration.GetConnectionString("RestaurantDb")
            ?? "Host=localhost;Port=5432;Database=xyf_restaurantos;Username=postgres;Password=postgres";

        services.AddDbContextFactory<RestaurantDbContext>(options => options.UseNpgsql(connectionString));
        services.AddDbContext<RestaurantDbContext>(options => options.UseNpgsql(connectionString));
        services.AddSingleton<DatabaseBootstrapper>();
        services.AddSingleton<IEventAggregator, EventAggregator>();
        services.AddSingleton<MockRealtimeEventService>();
        services.AddSingleton<IRealtimeEventService>(provider => provider.GetRequiredService<MockRealtimeEventService>());
        services.AddSingleton<IHostedService>(provider => provider.GetRequiredService<MockRealtimeEventService>());

        services.AddSingleton<IRestaurantDataService, PostgreSqlRestaurantDataService>();
        services.AddSingleton<ISessionService, SessionService>();
        services.AddSingleton<IPermissionService, PermissionService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddSingleton<IPdfExportService, PdfExportService>();
        services.AddTransient<IUnitOfWork, EfUnitOfWork>();
        services.AddSingleton<IAuthenticationService, AuthenticationService>();
        services.AddTransient<IAuditService, AuditService>();
        services.AddSingleton<IValidationService<MenuItem>, MenuItemValidationService>();
        services.AddSingleton<IEnterpriseReadinessService, EnterpriseReadinessService>();
        services.AddSingleton<IAdvancedOperationsService, AdvancedOperationsService>();

        services.AddTransient<LoginWindowViewModel>();
        services.AddTransient<ShellViewModel>();
        services.AddTransient<MenuManagementViewModel>();
        services.AddTransient<WaiterPanelViewModel>();
        services.AddTransient<CashierPanelViewModel>();
        services.AddTransient<KitchenDisplayViewModel>();
        services.AddTransient<AdminPanelViewModel>();
        services.AddTransient<EmployeeManagementViewModel>();
        services.AddTransient<InventoryManagementViewModel>();
        services.AddTransient<ReportingViewModel>();
        services.AddTransient<BranchOperationsViewModel>();
        services.AddTransient<SyncCenterViewModel>();
        services.AddTransient<SetupWizardViewModel>();

        services.AddTransient<LoginWindow>();
        services.AddTransient<ShellWindow>();
        services.AddTransient<SetupWizardWindow>();
    }
}
