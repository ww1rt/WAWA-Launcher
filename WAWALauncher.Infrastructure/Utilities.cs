using System.Diagnostics;
using System.Runtime.InteropServices;

namespace WAWALauncher.Infrastructure
{
    public static class Utilities
    {
        public static void Open(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Path cannot be empty.", nameof(path));

            if (!Directory.Exists(path))
                throw new DirectoryNotFoundException($"Directory not found: {path}");

            var startInfo = new ProcessStartInfo { UseShellExecute = false };

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                startInfo.FileName = "explorer.exe";
                startInfo.Arguments = $"\"{path}\"";
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                startInfo.FileName = "open";
                startInfo.Arguments = $"\"{path}\"";
            }
            else
            {
                startInfo.FileName = "xdg-open";
                startInfo.Arguments = $"\"{path}\"";
            }

            Process.Start(startInfo);
        }

        /// <summary>
        /// Coverts the given amount of bytes to the same amount with given prefix
        /// </summary>
        /// <param name="value">Value.</param>
        /// <param name="prefix">Prefix.</param>
        /// <returns>Same amount but denominated to prefix.</returns>
        public static long BytesAs(this long value, MemorySizePrefix prefix)
        {
            //TODO: make this method stronger
            // because this implementation can return bad values in cases when amount less than prefix weight. 
            if (prefix == MemorySizePrefix.Bytes) return value;
            
            long result = value;
            for (int i = 0; i <= (int)prefix; i++)
            {
                result /= 1024;
            }
            return result;
        }
    }
}
