using WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;

namespace WAWALauncher.Services.Models;

public class ModloaderInstallationPlanUnit : InstallationPlanUnitBase
{
    public string VersionId { get; set; }
    public ModloaderType ModloaderType { get; set; }
}