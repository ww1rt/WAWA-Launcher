using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Services
{
    public interface IAssetsManagerService
    {
        public Task DownloadAssets(IProgress<AssetManagerStatus> progress, CancellationToken ct);
        public Task UnpackAssets();

        public Task<AssetsState> GetVersionsInformation(IProgress<AssetManagerStatus> progress, CancellationToken ct);
    }
}
