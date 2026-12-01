using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services
{
    /// <summary>
    /// Represents the current stage of assets manager.
    /// </summary>
    public enum AssetManagerStage
    {
        /// <summary>
        /// Initial state.
        /// </summary>
        StandBy = 0,

        /// <summary>
        /// Sets when manager getting information about new updates.
        /// </summary>
        CheckingForUpdates = 1,

        /// <summary>
        /// Sets when manager downloadig the core of game.
        /// </summary>
        DownloadingCore = 2,

        /// <summary>
        /// Sets when manager downloading the mods.
        /// </summary>
        DownloadingMods = 3,

        /// <summary>
        /// Sets when manager downloading the configs.
        /// </summary>
        DownloadingResources = 4,

        /// <summary>
        /// Sets when downloads was finished.
        /// </summary>
        DownloadingComplete = 5,

        /// <summary>
        /// Sets when manager extracting downloaded files to their destinations.
        /// </summary>
        ApplyingChanges = 6,

        /// <summary>
        /// Sets when manager checks the hashes of installed game.
        /// </summary>
        CheckingInstallation = 7,
    }
}
