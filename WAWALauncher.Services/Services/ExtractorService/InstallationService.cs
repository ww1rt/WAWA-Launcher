using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;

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
        public async Task Install(UpdatePlanEntity updatePlan)
        {
            var strategies = _installationStrategiesFactory.CreateStrategy(updatePlan);
            var context = new InstallationContext();
            foreach (var strategy in strategies)
            {
                context.SetStrategy(strategy);
                await context.Execute();
            } 
        }
    }
}
