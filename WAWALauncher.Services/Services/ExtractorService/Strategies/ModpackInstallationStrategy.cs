using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;
using WAWALauncher.Infrastructure;

namespace WAWALauncher.Services.Services.ExtractorService.Strategies
{
    internal class ModpackInstallationStrategy : IInstallationStrategy
    {
        private readonly string _destinationPath;
        private readonly string _sourcePath;
        private readonly bool _purgeDestinationFolder;

        public ModpackInstallationStrategy(string destinationPath, string sourcePath, bool purgeDestinationFolder)
        {
            _destinationPath = Path.Combine(destinationPath, CommonConstants.Mods);
            _sourcePath = sourcePath;
            _purgeDestinationFolder = purgeDestinationFolder;
        }

        public async Task Execute()
        {
            try
            {
                if (!Path.Exists(_destinationPath))
                    Directory.CreateDirectory(_destinationPath);

                if (_purgeDestinationFolder)
                    Directory.Delete(_destinationPath, true);

                await ZipFile.ExtractToDirectoryAsync(_sourcePath, _destinationPath, true);
            }
            catch (Exception ex) 
            {
                throw;
            }
        }
    }
}
