using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace WAWALauncher.Services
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
    }
}
