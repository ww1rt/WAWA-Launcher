using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using MinecraftLaunch.Launch;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services;
using WAWALauncher.Services.Services;
using WAWALauncher.Services.Services.CommonServices;
using WAWALauncher.Services.Services.ExtractorService;
using WAWALauncher.ViewModels;

namespace WAWALauncher.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddViewModels (this IServiceCollection viewModels)
        {
            viewModels.AddTransient<MainWindowViewModel>();
            viewModels.AddTransient<LogsViewModel>(); 
        }

        public static void AddServices(this IServiceCollection services)
        {
            services.AddSingleton<MinecraftRunner>();
            services.AddTransient<ILauncherService, LauncherService>();
            services.AddTransient<IAssetsManagerService, AssetsManagerService>();
            services.AddTransient<IJsonFileService, JsonFileService>();
            services.AddTransient<IInstallationService, InstallationService>();
            services.AddTransient<IInstallationStrategiesFactory, InstallationStrategiesFactory>();
        }
    }
}
