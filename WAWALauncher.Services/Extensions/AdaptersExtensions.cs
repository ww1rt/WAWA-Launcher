using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Extensions
{
    /// <summary>
    /// Provides the internal adapter extensions.
    /// </summary>
    internal static class AdaptersExtensions
    {
        /// <summary>
        /// Returns the asset manager stage of execution for the outer progress object evaluated on base of given update unit.
        /// </summary>
        /// <param name="unit">Update unit.</param>
        /// <returns>Stage of manager.</returns>
        /// <exception cref="NotImplementedException">Thrown when asset type is not described or unsupported.</exception>
        public static AssetManagerStage EvaluateStage(this UpdatePlanUnitEntity? unit)
        {
            return unit.AssetType switch
            {
                AssetType.GameCore => AssetManagerStage.DownloadingCore,
                AssetType.ModLoader => AssetManagerStage.DownloadingMods,
                AssetType.Modpack => AssetManagerStage.DownloadingResources,
                _ => throw new NotImplementedException("Unknown asset type"),
            };
        }
    }
}
