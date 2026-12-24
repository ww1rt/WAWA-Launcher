using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.Models;

namespace WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;

public class InstallationPlan
{
    public string ProjectName { get; set; }
    public bool IsActive => _planUnits.Count != 0;
    private List<InstallationPlanUnitBase> _planUnits;
    
    public IReadOnlyList<InstallationPlanUnitBase> PlanUnits => _planUnits;
    
    public InstallationPlan(BranchManifest manifest, bool IsFreshInstall = false)
    {
        if (IsFreshInstall)
        {
            AddCore(manifest.BranchId);
            AddModloader($"{manifest.ModloaderType}-{manifest.BranchId}", manifest.ModloaderType);
        }
        AddModpack(manifest.ModpackUrl, $"{CommonConstants.Mods}-{manifest.ModpackVersion}.zip");
        AddModpack(manifest.ResourcesUrl, $"{CommonConstants.ResourcesFile}-{manifest.ResourcesVersion}.zip");
    }

    public void Deactivate()
    {
        _planUnits.Clear();
    }

    public void RemoveUnit(AssetType assetType)
    {
        if (!IsActive)
            throw new InvalidOperationException("Plan deactivated. Changes are restricted.");
        
        _planUnits.RemoveAll(x => x.AssetType == assetType);
    }
    
    
    private void AddCore(string versionId)
    {
        ValidateDuplication(AssetType.GameCore);
        
        _planUnits.Add(new GameCoreInstallationPlanUnit()
        {
            AssetType = AssetType.GameCore,
            VersionId = versionId,
            VersionName = ProjectName,
        });
    }

    private void AddModloader(string versionId, ModloaderType modloaderType)
    {
        ValidateDuplication(AssetType.ModLoader);
        _planUnits.Add(new ModloaderInstallationPlanUnit()
        {
            AssetType = AssetType.ModLoader,
            ModloaderType = modloaderType,
            VersionId = versionId,
        });
    }

    private void AddModpack(string url, string archiveName)
    {
        ValidateDuplication(AssetType.Modpack);
        _planUnits.Add(new ProjectFilesInstallationPlanUnit
        {
            AssetType = AssetType.Modpack,
            ArchiveFileName = archiveName,
            URL = url,
            CleanupBeforeUpdate = true,
        });
    }

    private void AddResources(string url, string archiveName)
    {
        ValidateDuplication(AssetType.Resources);
        _planUnits.Add(new ProjectFilesInstallationPlanUnit
        {
            AssetType = AssetType.Modpack,
            ArchiveFileName = archiveName,
            URL = url,
            CleanupBeforeUpdate = false,
        });
    }

    /// <summary>
    /// Returns true in case when unit not exists in plan. Otherwise, throws exception.
    /// </summary>
    /// <param name="assetType">Type of asset.</param>
    /// <exception cref="ArgumentException">Throws when given asset type already exists.</exception>
    private bool ValidateDuplication(AssetType assetType)
    {
        if (_planUnits.Any(x => x.AssetType == assetType))
            throw new ArgumentException($"Installation plan unit with assets type {assetType} already exists.");
        return true;
    }
}