using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Services.ExtractorService.Strategies
{
    public interface IInstallationStrategy
    {
        public Task Execute();
    }
}
