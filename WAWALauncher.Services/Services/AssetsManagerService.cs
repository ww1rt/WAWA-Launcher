using Downloader;
using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Extensions;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.ExtractorService;

namespace WAWALauncher.Services.Services
{
    public class AssetsManagerService : IAssetsManagerService
    {
        private readonly IJsonFileService _jsonFileService;
        private readonly IExtractorService _extractorService;

        public AssetsManagerService(IJsonFileService jsonFileService, IExtractorService extractorService)
        {
            _jsonFileService = jsonFileService;
            _extractorService = extractorService;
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

        public async Task<UpdatePlan> BuildUpdatePlan(IProgress<AssetManagerStatus> progress, CancellationToken ct)
        {
            
            var downloadedAssemblyVersionsFilename = Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename);

            progress.Report(new AssetManagerStatus(AssetManagerStage.StandBy, 100));

            new AssetManagerStatus(AssetManagerStage.CheckingForUpdates, 0);

            var innerProgress = new Progress<double>(percentValue =>
            {
                progress.Report(new AssetManagerStatus(AssetManagerStage.CheckingForUpdates, percentValue));
            });
            await Download(CommonConstants.AssemblyVersionsUrl, CommonConstants.LauncherSpecialFilesPath, "assembly.json", CreateConfiguration(), innerProgress , ct);
            //TODO: don't forget to remove that____________________________________________________________^^^^^^^^^^^^^______________________________________________
            var assembly = await _jsonFileService.ReadAsync<AssemblyModel>(Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.AssemblyVersionsFilename));

            progress.Report(new AssetManagerStatus(AssetManagerStage.StandBy, 100));

            return await CreateUpdatePlan(assembly);

        }

        private async Task<UpdatePlan> CreateUpdatePlan(AssemblyModel assembly)
        {
            var downloadedAssemblyVersionsFilename = Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename);

            var plan = new UpdatePlan(assembly);

            if (!File.Exists(downloadedAssemblyVersionsFilename))
            {
                return plan;
            }
            else 
            {
                var downloadedAssembly = await _jsonFileService.ReadAsync<AssemblyModel>(downloadedAssemblyVersionsFilename);

                if (downloadedAssembly == assembly)
                {
                    plan.DeactivatePlan();
                    return plan;
                    
                }
                else
                {
                    if (assembly.CoreVersion == downloadedAssembly.CoreVersion)
                        plan.ChangeUnit(AssetType.Core, false);

                    if (assembly.ModpackVersion == downloadedAssembly.ModpackVersion)
                        plan.ChangeUnit(AssetType.Mods, false);

                    if (assembly.ResourcesVersion == downloadedAssembly.ResourcesVersion)
                        plan.ChangeUnit(AssetType.Resources, false);

                    return plan;
                }
            }            
        }
        public async Task DownloadAssets(UpdatePlan updatePlan, IProgress<AssetManagerStatus> progress, CancellationToken ct)
        {
            progress.Report(new AssetManagerStatus(AssetManagerStage.StandBy, 100));
            var assembly = await _jsonFileService.ReadAsync<AssemblyModel>(
                Path.Combine(CommonConstants.LauncherSpecialFilesPath, 
                             CommonConstants.AssemblyVersionsFilename));

            if (!Path.Exists(CommonConstants.LauncherDownloadsPath))
                Directory.CreateDirectory(CommonConstants.LauncherDownloadsPath);

            foreach (var unit in updatePlan.Units)
            {
                var innerProgress = new Progress<double>(p =>
                {
                    progress.Report(new AssetManagerStatus(unit.EvaluateStage(), p));
                });
                await Download(unit.URL, Path.Combine(CommonConstants.LauncherDownloadsPath, updatePlan.AssemblyName), unit.ArchiveFileName, CreateConfiguration(), innerProgress, ct);
            }

            //var coreProgress = new Progress<double>(p =>
            //{
            //    progress.Report(new AssetManagerStatus(AssetManagerStage.DownloadingCore, p));
            //
            //});
            //await Download(assembly.CoreURL, CommonConstants.LauncherDownloadsPath, null, CreateConfiguration(), coreProgress, ct);

            progress.Report(new AssetManagerStatus(AssetManagerStage.DownloadingComplete, 0));

            progress.Report(new AssetManagerStatus(AssetManagerStage.ApplyingChanges, 0));

            await _extractorService.Extract(updatePlan);

        }

        public async Task UnpackAssets(UpdatePlan updatePlan, IProgress<AssetManagerStatus> progress, CancellationToken ct)
        {
            await _extractorService.Extract(updatePlan);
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
