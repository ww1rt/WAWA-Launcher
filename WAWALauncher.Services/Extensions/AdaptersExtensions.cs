using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Extensions
{
    internal static class AdaptersExtensions
    {
        public static AssetManagerStage EvaluateStage(this UpdatePlanUnit? unit)
        {
            return unit.AssetType switch
            {
                AssetType.Core => AssetManagerStage.DownloadingCore,
                AssetType.Mods => AssetManagerStage.DownloadingMods,
                AssetType.Resources => AssetManagerStage.DownloadingResources,
                _ => throw new NotImplementedException("Unknown asset type"),
            };
        }
    }
}
