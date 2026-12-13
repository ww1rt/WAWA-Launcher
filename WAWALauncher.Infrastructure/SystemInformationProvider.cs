using System.Runtime.InteropServices;

namespace WAWALauncher.Infrastructure;

public static class SystemInformationProvider
{
    public static long ResolveTotalRamMb()
    {
        var memory = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;

        
    }
}