using System.Runtime.InteropServices;

namespace WAWALauncher.Infrastructure;

public static class SystemInformationProvider
{
    public static long ResolveTotalRamGb()
    {
        return GC.GetGCMemoryInfo()
            .TotalAvailableMemoryBytes
            .BytesAs(MemorySizePrefix.Gigabytes);
    }
    
    public static string GetOsVersion()
    {
        return Environment.OSVersion.VersionString;
    }

    
}