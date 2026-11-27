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
        public AssetsManagerService(IJsonFileService jsonFileService)
        {
            this._jsonFileService = jsonFileService;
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

        public async Task<AssetsManagerResult> GetVersionsInformation(IProgress<double> progress, CancellationToken ct)
        {
            var downloadedAssemblyVersionsFilename = Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename);
            await Download(CommonConstants.AssemblyVersionsUrl, CommonConstants.LauncherSpecialFilesPath, CommonConstants.AssemblyVersionsFilename, CreateConfiguration(), progress, ct);
            var assembly = await _jsonFileService.ReadAsync<AssemblyModel>(Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.AssemblyVersionsFilename));

            if(File.Exists(downloadedAssemblyVersionsFilename))
            {
                var downloadedAssembly = await _jsonFileService.ReadAsync<AssemblyModel>(downloadedAssemblyVersionsFilename);
                if (downloadedAssembly == assembly)
                {
                    //return "versions are equal"
                    return AssetsManagerResult.VersionsEqual;
                }
                else
                {
                    //return new version found - download needed
                    return AssetsManagerResult.NewVersionAvailable;
                }
            }
            else
            {
                //return version not found - download needed
                return AssetsManagerResult.InstallationNotFound;
            }
        }
        public async Task DownloadAssets(IProgress<double> progress, CancellationToken ct)
        {
            var assembly = await _jsonFileService.ReadAsync<AssemblyModel>(
                Path.Combine(CommonConstants.LauncherSpecialFilesPath, 
                             CommonConstants.AssemblyVersionsFilename));

            await Download(assembly.CoreURL, CommonConstants.LauncherDownloadsPath, null, CreateConfiguration(), progress, ct);

            throw new NotImplementedException();
        }

        public Task UnpackAssets()
        {
            throw new NotImplementedException();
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
