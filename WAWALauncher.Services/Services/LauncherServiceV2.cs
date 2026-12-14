using MinecraftLaunch.Base.Models.Game;
using MinecraftLaunch.Launch;

namespace WAWALauncher.Services.Services;

public class LauncherServiceV2 : ILauncherService
{
    private MinecraftRunner _minecraftRunner;

    public async Task Initialize()
    {
        _minecraftRunner = new MinecraftRunner(new LaunchConfig
        {
            Account = account,
            IsFullscreen = false,
            IsEnableIndependency = true,
            Width = 854,
            Height = 480,
            MinMemorySize = 512,
            MaxMemorySize = 1024,
            JavaPath = javaPath,
            LauncherName = "WAWALauncher",
            NativesFolder = null,
            ServerInfo = null,
            SaveName = null,
            JvmArguments = null
        }, mine)
    }
    public async Task LaunchGame()
    {
        
    }
}