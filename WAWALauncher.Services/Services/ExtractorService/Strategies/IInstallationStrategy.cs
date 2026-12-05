using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Services.ExtractorService.Strategies
{
    /// <summary>
    /// Represents the strategy of installation.
    /// </summary>
    /// <remarks>See the Strategy GoF Pattern.</remarks>
    public interface IInstallationStrategy
    {
        /// <summary>
        /// Executes the strategy.
        /// </summary>
        public Task Execute();
    }
}
