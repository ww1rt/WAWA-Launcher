using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Data;
using System.Linq;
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
        
        private readonly LogsViewModel _logsPageViewModel;

        private UpdatePlanEntity _updatePlan;

        [ObservableProperty]
        private ObservableObject _currentView;

        [ObservableProperty]
        private bool _isLaunching;

        [ObservableProperty]
        private bool _isDownloading;

        [ObservableProperty]
        private string _statusText = "Готов к запуску";

        [ObservableProperty]
        private double _downloadProgress = 0;

        public MainWindowViewModel()
        {
          
        }

        public MainWindowViewModel(ILauncherService launcherService, IAssetsManagerService assetsManagerService, LogsViewModel logsPageViewModel)
        {
            _launcherService = launcherService;
            _assetsManagerService = assetsManagerService;
            _logsPageViewModel = logsPageViewModel;
            _currentView = _logsPageViewModel;
        }

        [RelayCommand(CanExecute = nameof(CanLaunch))]
        private async Task PlayAsync(CancellationToken ct)
        {
            try
            {
                IsLaunching = true;
                StatusText = "Запуск игры...";

                await _launcherService.Initialize(); 
                var t = new LauncherService();
                //await t.LaunchGame();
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
        private bool CanLaunch() => !IsLaunching;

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
                _updatePlan = await _assetsManagerService.BuildUpdatePlan(progress, ct);
                StatusText = EvaluateStatusText(_updatePlan);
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

            if (_updatePlan.PlanType != UpdatePlanType.Deactivated)
            {
                DownloadProgress = 0;
                //StatusText += $"\nВышла новая версия сборки.\nСкачиваю...";
                //TODO: Download just described in plan units.
                await _assetsManagerService.ExecuteUpdatePlan(_updatePlan, progress, ct);

                //await _assetsManagerService.UnpackAssets(_updatePlan, progress, ct);
            }
            else
            {
                StatusText += $"\nИгра готова к запуску.";
            }
        }

        private string EvaluateStatusText(UpdatePlanEntity updatePlan)
        {
            if (updatePlan.PlanType == UpdatePlanType.Full) return $"Необходима полная загрузка.";
            if (updatePlan.PlanType == UpdatePlanType.Partial) return $"Необходимо частичное обновление.\nСкачиваемые компоненты: {string.Join("\n    ", updatePlan.Units.Select(u => u.AssetType.ToString()))}";
            if (updatePlan.PlanType == UpdatePlanType.Deactivated) return $"Обновления не требуются.";
            throw new ArgumentException("Incorrect state of update plan.");
        }

        private bool CanDownload() => !IsDownloading;
    }
}
