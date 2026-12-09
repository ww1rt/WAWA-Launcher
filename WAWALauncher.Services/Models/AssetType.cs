using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Models
{
    /// <summary>
    /// Describes the types of downloadable assets.
    /// </summary>
    public enum AssetType
    {
        /// <summary>
        /// Represents the other assets.
        /// </summary>
        Other = 0,

        /// <summary>
        /// Represents the game core.
        /// </summary>
        Core = 1,

        /// <summary>
        /// Represents the mods.
        /// </summary>
        Mods = 2,

        /// <summary>
        /// Represents the resources and configurations.
        /// </summary>
        Resources = 3,
    }
}
