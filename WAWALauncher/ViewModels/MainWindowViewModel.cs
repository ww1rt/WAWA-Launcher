using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading;
using System.Threading.Tasks;
using WAWALauncher.Services;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services;

namespace WAWALauncher.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly ILauncherService _launcherService;
        private readonly IAssetsManagerService _assetsManagerService;

        private AssetsState downloadIsNeeded;

        [ObservableProperty]
        private bool _isLaunching;

        [ObservableProperty]
        private bool _isDownloading;

        [ObservableProperty]
        private string _statusText = "Готов к запуску";

        [ObservableProperty]
        private double _downloadProgress = 0;


        public MainWindowViewModel(ILauncherService launcherService, IAssetsManagerService assetsManagerService)
        {
            _launcherService = launcherService;
            _assetsManagerService = assetsManagerService;
        }

        [RelayCommand(CanExecute = nameof(CanLaunch))]
        private async Task PlayAsync(CancellationToken ct)
        {
            try
            {
                IsLaunching = true;
                StatusText = "Запуск игры...";

                // Твой асинхронный код
                await _launcherService.LaunchGame("");

                StatusText = "Игра запущена";
            }

            catch (OperationCanceledException)
            {
                StatusText = "Запуск отменён";
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsLaunching = false;
                PlayCommand.NotifyCanExecuteChanged(); // Обновляем состояние кнопки
            }
        }

        // Метод для CanExecute
        private bool CanLaunch() => !IsLaunching && downloadIsNeeded == AssetsState.VersionsEqual;

        [RelayCommand(CanExecute = nameof(CanDownload))]
        private async Task DownloadAsync(CancellationToken ct) 
        {
            IProgress<AssetManagerStatus> progress = new Progress<AssetManagerStatus>(p =>
            {
                DownloadProgress = p.Percent;
                StatusText = $"{p.Stage.ToString()}"; 
            });

            try
            {
                IsDownloading = true;
                downloadIsNeeded = await _assetsManagerService.GetVersionsInformation(progress, ct);
                //StatusText = "Версии получены";
                DownloadProgress = 100;
            }
            catch (InvalidOperationException ex) 
            {
                StatusText = ex.Message;
                IsDownloading = false;
                DownloadProgress = 0;
            }
            catch (OperationCanceledException ex)
            {
                StatusText = ex.Message;
                IsDownloading = false;
                DownloadProgress = 0;
            }
            catch (Exception ex) 
            {
                StatusText = $"Произошла неизвестная ошибка. Подробности...\n{ex.Message}";
                IsDownloading = false;
                DownloadProgress = 0;
            }

            if (downloadIsNeeded == AssetsState.NewVersionAvailable)
            {
                DownloadProgress = 0;
                //StatusText += $"\nВышла новая версия сборки.\nСкачиваю...";
                await _assetsManagerService.DownloadAssets(progress, ct);
            } else if (downloadIsNeeded == AssetsState.InstallationNotFound)
            {
                DownloadProgress = 0;
                StatusText += $"\nИгра не установлена.\nСкачиваю...";
                await _assetsManagerService.DownloadAssets(progress, ct);
            }
            else
            {
                StatusText += $"\nИгра готова к запуску.";
            }
        }

        private bool CanDownload() => !IsDownloading;
    }
}
