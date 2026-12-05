using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.ExtractorService.Strategies;

namespace WAWALauncher.Services
{
    public interface IInstallationStrategiesFactory
    {
        List<IInstallationStrategy> CreateStrategy(UpdatePlan updatePlan);
    }
}