using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Services;
using WAWALauncher.ViewModels;

namespace WAWALauncher.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddViewModels (this IServiceCollection viewModels)
        {
            viewModels.AddTransient<MainWindowViewModel>();
        }

        public static void AddServices(this IServiceCollection services)
        {
            services.AddTransient<ILauncherService, LauncherService>();
            services.AddTransient<IAssetsManagerService, AssetsManagerService>();
            services.AddTransient<IJsonFileService, JsonFileService>();
            services.AddSingleton<IInterServiceDataVault, InterServiceDataVault>();
        }
    }
}
