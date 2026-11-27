using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services
{
    public enum AssetsManagerResult
    {
        VersionsEqual = 0,
        NewVersionAvailable = 1,
        InstallationNotFound = 2,
    }
}
