using Downloader;
using Serilog;
using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Extensions;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.CommonServices;
using WAWALauncher.Services.Services.ExtractorService;

namespace WAWALauncher.Services.Services
{
    public class AssetsManagerService : IAssetsManagerService
    {
        private readonly IJsonFileService _jsonFileService;
        private readonly IInstallationService _installationService;

        public AssetsManagerService(IJsonFileService jsonFileService, IInstallationService extractorService)
        {
            _jsonFileService = jsonFileService;
            _installationService = extractorService;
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

        /// <summary>
        /// Gets the information about actual version from server and builds the update plan.
        /// </summary>
        /// <param name="progress">Outer progress object for progress reporting.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Update plan which can be processed in future.</returns>
        public async Task<UpdatePlanEntity> BuildUpdatePlan(IProgress<AssetManagerStatus> progress, CancellationToken ct)
        {
            Log.Information("Update plan building started");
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

        /// <summary>
        /// Gets the update plan and executes it.
        /// </summary>
        /// <param name="updatePlan">Update plan.</param>
        /// <param name="progress">Outer progress object for reporting.</param>
        /// <param name="ct">Cancellation token.</param>
        public async Task ExecuteUpdatePlan(UpdatePlanEntity updatePlan, IProgress<AssetManagerStatus> progress, CancellationToken ct)
        {
            if(updatePlan.PlanType == UpdatePlanType.Deactivated)
            {
                Log.Information("Update plan was deactivated.");
                return;
            }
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
           
            progress.Report(new AssetManagerStatus(AssetManagerStage.DownloadingComplete, 0));

            progress.Report(new AssetManagerStatus(AssetManagerStage.ApplyingChanges, 0));

            await _installationService.Install(updatePlan);

            var downloadedAssemblyVersionsFilename = Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename);
            await _jsonFileService.WriteAsync<AssemblyModel>(downloadedAssemblyVersionsFilename, assembly, ct);
            
            progress.Report(new AssetManagerStatus(AssetManagerStage.StandBy, 100));

        }

        private async Task<UpdatePlanEntity> CreateUpdatePlan(AssemblyModel assembly)
        {
            var downloadedAssemblyVersionsFilename = Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename);

            var plan = new UpdatePlanEntity(assembly);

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
                    progress?.Report(0); 
                };
            }
        }
    }
}
