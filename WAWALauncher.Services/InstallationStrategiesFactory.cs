using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;
using WAWALauncher.Services.Services.ExtractorService.Strategies;

namespace WAWALauncher.Services
{
    public class InstallationStrategiesFactory : IInstallationStrategiesFactory
    {
        /// <summary>
        /// Gets the update plan and creates the installation strategies based on plan units. 
        /// </summary>
        /// <param name="installationPlan">Update plan.</param>
        /// <param name="gameBaseDirectory"></param>
        /// <returns>List of installation strategies.</returns>
        /// <exception cref="NotImplementedException">Thrown when factory cannot create strategy.</exception>
        /// <remarks>See the Strategy GoF pattern.</remarks>
        public List<IInstallationStrategy> CreateStrategy(InstallationPlan installationPlan, string gameBaseDirectory)
        {
            var strategies = new List<IInstallationStrategy>();
            foreach (var unit in installationPlan.PlanUnits)
            {
                IInstallationStrategy stg;
                switch (unit.AssetType)
                {
                    case AssetType.GameCore:
                    {
                        stg = new CoreInstallationStrategy(
                            gameBaseDirectory, 
                            ((GameCoreInstallationPlanUnit)unit).VersionId, 
                            new Progress<double>());
                        break;
                    }
                    case AssetType.ModLoader:
                    {
                        stg = new ModloaderInstallationStrategy()
                        break;
                    }
                    case AssetType.Modpack:
                    {
                        
                        break;
                    }
                    default:
                    {
                        throw new NotImplementedException("Unknown asset type");
                    }
                }

                strategies.Add(stg);
            }

            return strategies;
        }  
    }
}
