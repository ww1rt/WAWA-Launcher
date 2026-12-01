using Downloader;
using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Services
{
    public class AssetsManagerService : IAssetsManagerService
    {
        private readonly IJsonFileService _jsonFileService;
        private readonly InterServiceDataVault _dataVault;
        public AssetsManagerService(IJsonFileService jsonFileService, InterServiceDataVault dataVault)
        {
            _jsonFileService = jsonFileService;
            _dataVault = dataVault;
        }

        private DownloadConfiguration CreateConfiguration(int chunkCount = 8, int maxTryAgainOnFailure = 3)
        {
            var downloadConfig = new DownloadConfiguration
            {
                ChunkCount = 8,
                MaxTryAgainOnFailure = 3,
                RequestConfiguration =
                {
                    UserAgent = $"WAWALauncher/1.0"
                }
            };

            return downloadConfig;
        }

        public async Task<AssetsState> GetVersionsInformation(IProgress<AssetManagerStatus> progress, CancellationToken ct)
        {
            
            var downloadedAssemblyVersionsFilename = Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename);

            progress.Report(new AssetManagerStatus(AssetManagerStage.StandBy, 100));

            new AssetManagerStatus(AssetManagerStage.CheckingForUpdates, 0);

            var innerProgress = new Progress<double>(percentValue =>
            {
                progress.Report(new AssetManagerStatus(AssetManagerStage.CheckingForUpdates, percentValue));
            });

            await Download(CommonConstants.AssemblyVersionsUrl, CommonConstants.LauncherSpecialFilesPath, CommonConstants.AssemblyVersionsFilename, CreateConfiguration(), innerProgress , ct);
            var assembly = await _jsonFileService.ReadAsync<AssemblyModel>(Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.AssemblyVersionsFilename));

            progress.Report(new AssetManagerStatus(AssetManagerStage.StandBy, 100));

            return await CreateUpdatePlan(assembly);

        }

        private async Task<AssetsState> CreateUpdatePlan(AssemblyModel assembly)
        {
            var downloadedAssemblyVersionsFilename = Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename);

            var plan = new UpdatePlan(assembly);

            if (!File.Exists(downloadedAssemblyVersionsFilename))
            {
                return AssetsState.InstallationNotFound;
            }
            else 
            {
                var downloadedAssembly = await _jsonFileService.ReadAsync<AssemblyModel>(downloadedAssemblyVersionsFilename);

                if (downloadedAssembly == assembly)
                {
                    plan.DeactivatePlan();
                    return AssetsState.VersionsEqual;
                }
                else
                {
                    if (assembly.CoreVersion == downloadedAssembly.CoreVersion)
                        plan.ChangeUnit(AssetType.Core, false);

                    if (assembly.ModpackVersion == downloadedAssembly.ModpackVersion)
                        plan.ChangeUnit(AssetType.Mods, false);

                    if (assembly.ResourcesVersion == downloadedAssembly.ResourcesVersion)
                        plan.ChangeUnit(AssetType.Resources, false);

                    return AssetsState.NewVersionAvailable;
                }
            }            
        }
        public async Task DownloadAssets(IProgress<AssetManagerStatus> progress, CancellationToken ct)
        {
            progress.Report(new AssetManagerStatus(AssetManagerStage.StandBy, 100));
            var assembly = await _jsonFileService.ReadAsync<AssemblyModel>(
                Path.Combine(CommonConstants.LauncherSpecialFilesPath, 
                             CommonConstants.AssemblyVersionsFilename));

            if (!Path.Exists(CommonConstants.LauncherDownloadsPath))
                Directory.CreateDirectory(CommonConstants.LauncherDownloadsPath);

            var coreProgress = new Progress<double>(p =>
            {
                progress.Report(new AssetManagerStatus(AssetManagerStage.DownloadingCore, p));

            });
            await Download(assembly.CoreURL, CommonConstants.LauncherDownloadsPath, null, CreateConfiguration(), coreProgress, ct);

            var modsProgress = new Progress<double>(p =>
            {
                progress.Report(new AssetManagerStatus(AssetManagerStage.DownloadingMods, p));

            });
            await Download(assembly.ModpackURL, CommonConstants.LauncherDownloadsPath, null, CreateConfiguration(), modsProgress, ct);

            var resourcesProgress = new Progress<double>(p =>
            {
                progress.Report(new AssetManagerStatus(AssetManagerStage.DownloadingResources, p));

            });
            await Download(assembly.ResourcesURL, CommonConstants.LauncherDownloadsPath, null, CreateConfiguration(), resourcesProgress, ct);

            progress.Report(new AssetManagerStatus(AssetManagerStage.DownloadingComplete, 0));

        }

        public async Task UnpackAssets(IProgress<double> progress, CancellationToken ct)
        {
            
        }
        private async Task Download(string url, string directory, string filename, DownloadConfiguration downloadConfig, IProgress<double> progress, CancellationToken ct)
        {
            using var downloader = DownloadBuilder.New()
                .WithUrl(url)
                .WithDirectory(directory)
                .WithFileName(filename)
                .WithConfiguration(downloadConfig)
                .Build();

            downloader.DownloadProgressChanged += (sender, e) =>
            {
                progress?.Report(e.ProgressPercentage);
            };


            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                 await downloader.StartAsync(cts.Token);

                if (downloader.Package.Status == DownloadStatus.Failed)
                {
                    throw new InvalidOperationException("Download failed");
                }

                if (downloader.Package.Status == DownloadStatus.Stopped)
                {
                    throw new OperationCanceledException("Download was canceled by user");
                }
            }

            finally
            {
                downloader.DownloadProgressChanged -= (sender, e) => 
                { 
                    progress?.Report(0); };
            }
        }
    }
}
