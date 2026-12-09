using WAWALauncher.Services.Models;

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
        Task Install(UpdatePlanEntity updatePlan);
    }
}