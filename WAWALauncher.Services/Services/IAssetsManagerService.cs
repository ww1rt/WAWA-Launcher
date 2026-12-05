using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Services
{
    /// <summary>
    /// Represents the service which manage the game and launcher assets.
    /// </summary>
    public interface IAssetsManagerService
    {
        /// <summary>
        /// Gets the update plan and executes it.
        /// </summary>
        /// <param name="updatePlan">Update plan.</param>
        /// <param name="progress">Outer progress object for reporting.</param>
        /// <param name="ct">Cancellation token.</param>
        public Task ExecuteUpdatePlan(UpdatePlanEntity updatePlan, IProgress<AssetManagerStatus> progress, CancellationToken ct);

        /// <summary>
        /// Gets the information about actual version from server and builds the update plan.
        /// </summary>
        /// <param name="progress">Outer progress object for progress reporting.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Update plan which can be processed in future.</returns>
        public Task<UpdatePlanEntity> BuildUpdatePlan(IProgress<AssetManagerStatus> progress, CancellationToken ct);
    }
}
