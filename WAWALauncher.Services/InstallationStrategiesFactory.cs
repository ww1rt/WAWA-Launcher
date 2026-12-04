using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.ExtractorService.Strategies;

namespace WAWALauncher.Services
{
    public class InstallationStrategiesFactory
    {
        public List<IInstallationStrategy> CreateStrategy(UpdatePlan updatePlan)
        {
            var strategies = new List<IInstallationStrategy>();
            foreach (var unit in updatePlan.Units)
            {
                var stg = Create(unit);
                strategies.Add(stg);
            }

            return strategies;
        }

        private IInstallationStrategy Create(UpdatePlanUnit unit)
        {
            switch (unit.AssetType)
            {
                case AssetType.Core:
                {
                    return new CoreInstallationStrategy { };
                }
                case AssetType.Mods:
                {
                    return new ModpackInstallationStrategy { };
                }
                case AssetType.Resources:
                {
                    return new ResourcesInstallationStrategy { };
                }
                default:
                {
                    throw new NotImplementedException("Unknown asset type");
                }
            }
        }
    }
}
