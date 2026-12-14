using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Logging;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using WAWALauncher.Extensions;
using WAWALauncher.ViewModels;
using WAWALauncher.Views;
using Serilog;
using WAWALauncher.Infrastructure;
using System;
using System.IO;
using MinecraftLaunch;
using WAWALauncher.Infrastructure.Logging;

namespace WAWALauncher
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            var inMemorySink = new InMemoryLogSink();
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Sink(inMemorySink, Serilog.Events.LogEventLevel.Debug)
                .WriteTo.Console()
                .WriteTo.File(
                    Path.Combine(CommonConstants.LauncherSpecialFilesPath, $"log-{DateTime.UtcNow.ToString("yyMMdd-HHmmss")}.log"))
                .CreateLogger();

            InitializeHelper.Initialize(settings =>
            {
                settings.MaxThread = 256;
                settings.MaxFragment = 128;
                settings.MaxRetryCount = 4;
                settings.IsEnableMirror = false;
                settings.IsEnableFragment = false;
                settings.UserAgent = "WAWALauncher/1.0";
                
            });

            Log.Information("Initialization");
            Log.Information("Initialization of service collection");
            var collection = new ServiceCollection();

            collection.AddSingleton(inMemorySink);
            collection.AddViewModels();
            collection.AddServices();

            // Creates a ServiceProvider containing services from the provided IServiceCollection
            var services = collection.BuildServiceProvider();

            Log.Information("Service collection initialized");
            Log.Information("Creation of window");

            var vm = services.GetRequiredService<MainWindowViewModel>();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow
                {
                    DataContext = vm,
                };
            }

            base.OnFrameworkInitializationCompleted();
            Log.Information("Framework initialization completed");
        }
    }
}