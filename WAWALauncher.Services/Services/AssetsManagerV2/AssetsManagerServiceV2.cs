using Downloader;
using MinecraftLaunch.Base.Models.Game;
using MinecraftLaunch.Components.Parser;
using Serilog;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;
using WAWALauncher.Services.Services.CommonServices;
using WAWALauncher.Services.Services.ExtractorService;
using WAWALauncher.Services.Services.Models;

namespace WAWALauncher.Services.Services;

public class AssetsManagerServiceV2
{
    private readonly MinecraftParser _minecraftParser;
    private readonly IJsonFileService _jsonFileService;
    private readonly IInstallationService _installationService;

    public AssetsManagerServiceV2(IJsonFileService jsonFileService, IInstallationService installationService)
    {
        _jsonFileService = jsonFileService;
        _installationService = installationService;
        _minecraftParser = $"{CommonConstants.GetDefaultMinecraftInstallationPath}";
    }
    
    public async Task<bool> CheckInstallationAsync(string instanceId)
    {
        Log.Information($"Checking installation of minecraft version {instanceId}");
        try
        {
            var instance = _minecraftParser.GetMinecraft(instanceId);
            return instance != null;
        }
        catch (DirectoryNotFoundException ex)
        {
            Log.Information("No instances are installed");
            return false;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occured while checking installation");
            Log.Error(ex.Message);
            Log.Error(ex.StackTrace);
            throw;
        }
    }

    public async Task<List<MinecraftEntry>> ListInstalledVersions()
    {
        Log.Information($"Listing versions at {_minecraftParser.Root}");
        try
        {
            var instances = _minecraftParser.GetMinecrafts();
            foreach (var instance in instances)
            {
                Log.Information(
                    $"Found instance: Id: {instance.Id}, is vanilla: {instance.IsVanilla}, installation path {instance.ClientJarPath}");
            }
            return instances;
        }
        catch (Exception ex)
        {
            Log.Error($"Exception during listing versions: {ex.Message}");
            Log.Error($"{ex.StackTrace}");
            throw;
        }
    }

    public async Task<Project> DownloadProjectDefinition(IProgress<AssetManagerStatus> progress)
    {
        Log.Information("Downloading project definition...");
        var innerProgress = new Progress<double>(percentValue =>
        {
            progress.Report(new AssetManagerStatus(AssetManagerStage.CheckingForUpdates, percentValue));
        });
        try
        {
            await Download(CommonConstants.ProjectDefinitionUrl,
                CommonConstants.LauncherSpecialFilesPath,
                CommonConstants.ProjectDefinitionFileName,
                CreateConfiguration(),
                innerProgress,
                CancellationToken.None);
            
            Log.Debug("Project definition downloaded. Reading...");
            
            var project = await _jsonFileService
                .ReadAsync<Project>(
                    Path.Combine(CommonConstants.LauncherSpecialFilesPath,
                        CommonConstants.ProjectDefinitionFileName));
            Log.Debug("Project read.");
            return project;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occured while downloading project definition.");
            return new Project
            {
                //TODO use cached value as fallback.
                ProjectName = "...",
                Branches = []
            };
        }
    }

    public async Task<BranchManifest> GetBranchManifest(IProgress<AssetManagerStatus> progress, Branch branch)
    {
        try
        {
            Log.Information("Getting branch manifest...");
            var innerProgress = new Progress<double>(percentValue =>
            {
                progress.Report(new AssetManagerStatus(AssetManagerStage.CheckingForUpdates, percentValue));
            });
            var manifestName = $"{branch.BranchId}_manifest.json";
            await Download(branch.BranchManifestUrl, CommonConstants.GetManifestsStoragePath, manifestName,
                CreateConfiguration(), innerProgress, CancellationToken.None);
            var manifest = await _jsonFileService.ReadAsync<BranchManifest>(Path.Combine(
                CommonConstants.GetManifestsStoragePath,
                manifestName));

            return manifest;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occured while getting branch manifest.");
            Log.Error(ex.Message);
            Log.Error(ex.StackTrace);
            throw;
        }
    }

    public async Task<InstallationPlan> EvaluateInstallationPlan(BranchManifest manifest)
    {
        //In case when we have no installed games at directory, we have to install it from scratch. 
        var installationExists = await CheckInstallationAsync(manifest.BranchId);
        InstallationPlan installationPlan;
        if (!installationExists)
        {
            Log.Information($"Installation required: {manifest.BranchId}");
            installationPlan = new InstallationPlan(manifest, true);
        }
        else
        {
            installationPlan = new InstallationPlan(manifest);
        }

        return installationPlan;
    }
    
    public async Task Install( InstallationPlan plan, IProgress<AssetManagerStatus> progress)
    {
        _installationService.Install(plan);
    }
    
    private async Task Download(string url, string directory, string filename, DownloadConfiguration downloadConfig, IProgress<double> progress, CancellationToken ct)
    {
        await using var downloader = DownloadBuilder.New()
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
}