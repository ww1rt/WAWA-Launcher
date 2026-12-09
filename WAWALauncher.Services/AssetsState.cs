using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services
{
    /// <summary>
    /// Represents the state of assets (not)installed on user's machine.
    /// </summary>
    public enum AssetsState
    {
        /// <summary>
        /// Version on client equals version on server.
        /// </summary>
        VersionsEqual = 0,
        
        /// <summary>
        /// Version on server is newer than installed.
        /// </summary>
        NewVersionAvailable = 1,

        /// <summary>
        /// Installation not found.
        /// </summary>
        InstallationNotFound = 2,
    }
}
