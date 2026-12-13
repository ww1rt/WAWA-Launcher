using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;

namespace WAWALauncher.Services.SettingsService.Models
{
    internal class JVMSettings
    {
        public string JavaExecutablePath { get; set; }
        public int MinimumMemory {  get; set; }
        public int MaximumMemory { get; set; } = 4;
        public MemorySizePrefix prefix { get; set; } = MemorySizePrefix.Gigabytes;
        public string[] JavaArgs { get; set; }
    }
}
