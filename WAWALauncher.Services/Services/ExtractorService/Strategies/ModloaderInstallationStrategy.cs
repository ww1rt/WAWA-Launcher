using MinecraftLaunch.Base.EventArgs;
using MinecraftLaunch.Base.Models.Game;
using MinecraftLaunch.Components.Installer;
using WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;

namespace WAWALauncher.Services.Services.ExtractorService.Strategies;

public class ModloaderInstallationStrategy : IInstallationStrategy
{
    private readonly JavaEntry _javaEntry;
    private readonly string _versionId;
    private readonly string _destinationFolder;
    private readonly ModloaderType _modloaderType;
    private readonly string _branchId;
    private readonly IProgress<double> _progress;

    public ModloaderInstallationStrategy(JavaEntry javaEntry, string versionId, string destinationFolder, ModloaderType modloaderType, string branchId, IProgress<double> progress)
    {
        
        _javaEntry = javaEntry;
        _versionId = versionId;
        _destinationFolder = destinationFolder;
        _modloaderType = modloaderType;
        _branchId = branchId;
        _progress = progress;
    }

    public async Task Execute()
    {
        InstallerBase minecraftInstaller;

        switch (_modloaderType)
        {
            case ModloaderType.Forge:
                var latestForge = (await ForgeInstaller.EnumerableForgeAsync(_versionId, false)).FirstOrDefault();
                minecraftInstaller =
                    ForgeInstaller.Create(_destinationFolder, _javaEntry.JavaPath, latestForge, _branchId);
                break;
            case ModloaderType.NeoForge:
                var latestNeoForge = (await ForgeInstaller.EnumerableForgeAsync(_versionId, true)).FirstOrDefault();
                minecraftInstaller =
                    ForgeInstaller.Create(_destinationFolder, _javaEntry.JavaPath, latestNeoForge, _branchId);
                break;
            case ModloaderType.Fabric:
                var latestFabric = (await FabricInstaller.EnumerableFabricAsync(_versionId)).FirstOrDefault();
                minecraftInstaller = FabricInstaller.Create(_destinationFolder, latestFabric, _branchId);
                break;
            default:
                throw new ArgumentException("Unsupported mod loader.");
        }

        void OnProgress(object? sender, InstallProgressChangedEventArgs e) => _progress.Report(e.Progress);

        minecraftInstaller.ProgressChanged += OnProgress;
        try
        {
            await minecraftInstaller.InstallAsync();
        }
        finally
        {
            minecraftInstaller.ProgressChanged -= OnProgress;
            _progress.Report(0);
        }
        
        
    }
}