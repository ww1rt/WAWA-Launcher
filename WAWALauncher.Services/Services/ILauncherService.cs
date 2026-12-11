using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Services
{
    public interface ILauncherService
    {
        Task LaunchGame(LaunchOptions options);
    }
}
