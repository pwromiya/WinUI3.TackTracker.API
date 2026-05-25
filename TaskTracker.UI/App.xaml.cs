using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Serilog;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Infrastructure.Api;
using TaskTracker.Infrastructure.Services;
using TaskTracker.Realtime;
using TaskTracker.UI.Services;
using TaskTracker.UI.ViewModels;
using TaskTracker.UI.Views;
using System;

namespace TaskTracker.UI;

public partial class App : Microsoft.UI.Xaml.Application
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;
    public static LocalizationManager Strings => ServiceProvider.GetRequiredService<LocalizationManager>();

    /// <summary>UI thread dispatcher captured at startup for marshaling dialogs.</summary>
    public static DispatcherQueue? UiDispatcherQueue { get; private set; }

    public App()
    {
        InitializeComponent();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        ConfigureSerilog();

        var services = new ServiceCollection();
        ConfigureServices(services, configuration);
        ServiceProvider = services.BuildServiceProvider();

        var logger = ServiceProvider.GetRequiredService<ILogger<App>>();
        logger.LogInformation("WinUI 3 Application initialized successfully.");
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var locManager = ServiceProvider.GetRequiredService<LocalizationManager>();
        this.Resources["Loc"] = locManager;

        UiDispatcherQueue = DispatcherQueue.GetForCurrentThread();

        var windowService = ServiceProvider.GetRequiredService<IWindowService>();
        windowService.ShowRegister();
    }

    private void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000";

        services.AddHttpClient<IAuthApiService, AuthApiService>(c => c.BaseAddress = new Uri(apiBaseUrl));
        services.AddHttpClient<IProjectApiService, ProjectApiService>(c => c.BaseAddress = new Uri(apiBaseUrl));
        services.AddHttpClient<ITaskApiService, TaskApiService>(c => c.BaseAddress = new Uri(apiBaseUrl));
        services.AddHttpClient<IUserApiService, UserApiService>(c => c.BaseAddress = new Uri(apiBaseUrl));
        services.AddHttpClient<IRemarkApiService, RemarkApiService>(c => c.BaseAddress = new Uri(apiBaseUrl));

        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<ProjectsViewModel>();
        services.AddTransient<TasksViewModel>();
        services.AddSingleton<LanguageViewModel>();

        services.AddTransient<LoginView>();
        services.AddTransient<RegisterView>();
        services.AddTransient<MainView>();

        services.AddSingleton<WindowService>();
        services.AddSingleton<IWindowService>(sp => sp.GetRequiredService<WindowService>());
        services.AddSingleton<IXamlRootProvider>(sp => sp.GetRequiredService<WindowService>());
        services.AddSingleton<IMessageService, MessageService>();
        services.AddSingleton<ILanguageService, LanguageService>();
        services.AddSingleton<TokenStorage>();
        services.AddSingleton<LocalizationManager>();

        services.AddSingleton<ILoggerService, LoggerService>();
        services.AddSingleton<IErrorHandler, ErrorHandler>();

        // SignalR notification service (singleton — holds a single long-lived hub connection)
        services.AddSingleton<INotificationService>(
            _ => new SignalRNotificationService($"{apiBaseUrl}/hubs/tasks"));

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog();
            builder.SetMinimumLevel(LogLevel.Debug);
        });
    }

    private void ConfigureSerilog()
    {
        var logDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
        if (!Directory.Exists(logDirectory))
            Directory.CreateDirectory(logDirectory);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithProcessId()
            .WriteTo.Console()
            .WriteTo.File(
                path: Path.Combine(logDirectory, "log-.txt"),
                rollingInterval: RollingInterval.Day,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
    }
}
