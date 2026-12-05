using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Services.ExtractorService.Strategies;

namespace WAWALauncher.Services.Services.ExtractorService
{
    public class ExtractorContext
    {
        private IInstallationStrategy _strategy;
        public void SetStrategy(IInstallationStrategy strategy)
        {
            _strategy = strategy;
        }
        public async Task Execute()
        {
            if (_strategy == null)
            {
                throw new NullReferenceException("Strategy not set.");
            }
            await _strategy.Execute();
        }
    }
}
