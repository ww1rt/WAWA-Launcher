using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.ExtractorService.Strategies;

namespace WAWALauncher.Services
{
    /// <summary>
    /// Incapsulates the creation of installation strategies from the update plan.
    /// </summary>
    public interface IInstallationStrategiesFactory
    {
        /// <summary>
        /// Gets the update plan and creates the installation strategies based on plan units. 
        /// </summary>
        /// <param name="updatePlan">Update plan.</param>
        /// <returns>List of installation strategies.</returns>
        /// <exception cref="NotImplementedException">Thrown when factory cannot create strategy.</exception>
        /// <remarks>See the Strategy GoF pattern.</remarks>
        List<IInstallationStrategy> CreateStrategy(UpdatePlanEntity updatePlan);
    }
}