using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Services
{
    public interface IAssetsManagerService
    {
        public Task DownloadAssets(UpdatePlan updatePlan, IProgress<AssetManagerStatus> progress, CancellationToken ct);
        public Task UnpackAssets(UpdatePlan updatePlan, IProgress<AssetManagerStatus> progress, CancellationToken ct);

        public Task<UpdatePlan> BuildUpdatePlan(IProgress<AssetManagerStatus> progress, CancellationToken ct);
    }
}
