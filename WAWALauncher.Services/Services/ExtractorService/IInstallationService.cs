using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;

namespace WAWALauncher.Services.Services.ExtractorService
{
    /// <summary>
    /// Provides the methods that executes the update plan.
    /// </summary>
    public interface IInstallationService
    {
        /// <summary>
        /// Gets the update plan and executes the installation according with given plan.
        /// </summary>
        /// <param name="updatePlan">Update plan.</param>
        Task Install(InstallationPlan updatePlan, IProgress<AssetManagerStatus> progress);
    }
}