using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Compression;
using System.Text;
using MinecraftLaunch.Base.EventArgs;
using MinecraftLaunch.Components.Installer;

namespace WAWALauncher.Services.Services.ExtractorService.Strategies
{
    internal class CoreInstallationStrategy : IInstallationStrategy
    {
        private readonly string _destinationPath;
        private readonly string _versionId;
        private readonly IProgress<double> _progress;
        public CoreInstallationStrategy(string destinationPath, string versionId, IProgress<double> progress)
        {
            _destinationPath = destinationPath;
            _versionId = versionId;
            _progress = progress;
        }
        public async Task Execute()
        {
            var minecrafts = await VanillaInstaller.EnumerableMinecraftAsync();
            var mc = minecrafts.FirstOrDefault(x => x.Id == _versionId)
                ?? throw new InvalidOperationException($"Couldn't find Minecraft for version {_versionId}");
            var installer = VanillaInstaller.Create(_destinationPath, mc);
            
            void OnProgress(object? sender, InstallProgressChangedEventArgs e) => _progress.Report(e.Progress);

            installer.ProgressChanged += OnProgress;
            try
            {
                await installer.InstallAsync();
            }
            finally
            {
                installer.ProgressChanged -= OnProgress;
                _progress.Report(0);
            }

        }
    }
}
