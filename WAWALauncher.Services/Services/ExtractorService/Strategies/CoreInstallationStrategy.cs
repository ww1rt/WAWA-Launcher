using Serilog;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;

namespace WAWALauncher.Services.Services.ExtractorService.Strategies
{
    internal class CoreInstallationStrategy : IInstallationStrategy
    {
        private readonly string _destinationPath;
        private readonly string _sourcePath;
        private readonly bool _purgeDestinationFolder;
        public CoreInstallationStrategy(string destinationPath, string sourcePath, bool purgeDestinationFolder)
        {
            _destinationPath = destinationPath;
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
                {
                    Log.Debug("Purging destination directory");
                    Directory.Delete(_destinationPath, true);
                }
                Log.Debug($"Extracting {_sourcePath}");
                await ZipFile.ExtractToDirectoryAsync(_sourcePath, _destinationPath, true);
                Log.Debug($"Extracted {_sourcePath} to {_destinationPath}");
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}
