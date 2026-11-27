using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Services
{
    public interface IAssetsManagerService
    {
        public Task DownloadAssets(IProgress<double> progress, CancellationToken ct);
        public Task UnpackAssets();

        public Task<AssetsManagerResult> GetVersionsInformation(IProgress<double> progress, CancellationToken ct);
    }
}
