using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Services.ExtractorService
{
    public class ExtractorService : IExtractorService
    {
        private IInstallationStrategiesFactory _installationStrategiesFactory;

        public ExtractorService(IInstallationStrategiesFactory installationStrategiesFactory)
        {
            _installationStrategiesFactory = installationStrategiesFactory;
        }

        public async Task Extract(UpdatePlan updatePlan)
        {
            var strategies = _installationStrategiesFactory.CreateStrategy(updatePlan);
            var context = new ExtractorContext();
            foreach (var strategy in strategies)
            {
                context.SetStrategy(strategy);
                await context.Execute();
            } 
        }
    }
}
