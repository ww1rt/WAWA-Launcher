using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.ExtractorService.Strategies;

namespace WAWALauncher.Services
{
    public class InstallationStrategiesFactory : IInstallationStrategiesFactory
    {
        public List<IInstallationStrategy> CreateStrategy(UpdatePlan updatePlan)
        {
            var strategies = new List<IInstallationStrategy>();
            foreach (var unit in updatePlan.Units)
            {
                IInstallationStrategy stg;
                switch (unit.AssetType)
                {
                    case AssetType.Core:
                    {
                        stg = new CoreInstallationStrategy(
                            CommonConstants.GetDefaultMinecraftInstallationPath, 
                            Path.Combine(
                                [
                                    CommonConstants.LauncherDownloadsPath, 
                                    updatePlan.AssemblyName, 
                                    unit.ArchiveFileName
                                ]),
                            true);
                        break;
                    }
                    case AssetType.Mods:
                    {
                        stg = new ModpackInstallationStrategy(
                            CommonConstants.GetDefaultMinecraftInstallationPath, 
                            Path.Combine(
                                [
                                    CommonConstants.LauncherDownloadsPath,
                                    updatePlan.AssemblyName,
                                    unit.ArchiveFileName
                                ]),
                            true);
                        break;
                    }
                    case AssetType.Resources:
                    {
                        stg = new ResourcesInstallationStrategy(CommonConstants.GetDefaultMinecraftInstallationPath,
                            Path.Combine(
                                [
                                    CommonConstants.LauncherDownloadsPath,
                                    updatePlan.AssemblyName,
                                    unit.ArchiveFileName
                                ]),
                            true);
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
