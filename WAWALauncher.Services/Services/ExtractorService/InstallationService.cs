using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;

namespace WAWALauncher.Services.Services.ExtractorService
{
    /// <inheritdoc/>
    public class InstallationService : IInstallationService
    {
        private IInstallationStrategiesFactory _installationStrategiesFactory;

        public InstallationService(IInstallationStrategiesFactory installationStrategiesFactory)
        {
            _installationStrategiesFactory = installationStrategiesFactory;
        }

        ///<inheritdoc/>
        public async Task Install(InstallationPlan plan, IProgress<AssetManagerStatus> progress)
        {
            var strategies = _installationStrategiesFactory.CreateStrategy(plan, TODO);
            var context = new InstallationContext();
            foreach (var strategy in strategies)
            {
                context.SetStrategy(strategy);
                await context.Execute();
            }
        }
    }
}
