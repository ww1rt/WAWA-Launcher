using Serilog;
using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Services.ExtractorService.Strategies;

namespace WAWALauncher.Services.Services.ExtractorService
{
    /// <summary>
    /// Represents the installation context.
    /// </summary>
    /// <remarks>Implements the context class in Strategy pattern.</remarks>
    public class InstallationContext
    {
        private IInstallationStrategy _strategy;
        public void SetStrategy(IInstallationStrategy strategy)
        {
            _strategy = strategy;
        }   

        /// <summary>
        /// Starts the execution of strategy.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NullReferenceException"></exception>
        public async Task Execute()
        {
            if (_strategy == null)
            {
                Log.Error("Cannot execute: strategy is not set");
                throw new NullReferenceException("Strategy not set.");
            }
            await _strategy.Execute();
        }
    }
}
