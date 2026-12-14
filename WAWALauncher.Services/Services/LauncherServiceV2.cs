using MinecraftLaunch.Base.Models.Game;
using MinecraftLaunch.Components.Authenticator;
using MinecraftLaunch.Components.Parser;
using MinecraftLaunch.Extensions;
using MinecraftLaunch.Launch;
using MinecraftLaunch.Utilities;
using Serilog;
using WAWALauncher.Infrastructure;

namespace WAWALauncher.Services.Services;

public class LauncherServiceV2 : ILauncherService
{
    private MinecraftRunner _minecraftRunner;
    private MinecraftParser _minecraftParser;
    
    public async Task Initialize()
    {
        try
        {
            _minecraftParser = $"{CommonConstants.GetDefaultMinecraftInstallationPath}";
            Log.Information("Enumerating minecraft instances");
            _minecraftParser.GetMinecrafts().ForEach(x =>
            {
                Log.Information($"Id: {x.Id},  Version: {x.Version} at {x.MinecraftFolderPath}");
            });
            var minecraft = _minecraftParser.GetMinecraft(_minecraftParser.GetMinecrafts().First().Id);
            Log.Information("Creating user...");
            var account = new OfflineAuthenticator().Authenticate("DEBUG");
            Log.Information($"User created. Type: {account.Type}, Name: {account.Name}, UUID: {account.Uuid}");
            Log.Information($"Getting information about java");
            
            var javas = await JavaUtil.EnumerableJavaAsync().ToListAsync();
            foreach (var java in javas)
            {
                Log.Information($"Java: {java}");
            }
            var usedJava = javas.First();
            _minecraftRunner = new MinecraftRunner(new LaunchConfig
            {
                Account = account,
                IsFullscreen = false,
                IsEnableIndependency = true,
                Width = 854,
                Height = 480,
                MinMemorySize = 512,
                MaxMemorySize = 2048,
                JavaPath = minecraft.GetAppropriateJava(javas),
                LauncherName = "WAWALauncher",
                ServerInfo = null,
                SaveName = null,
                JvmArguments = new List<string>(),
            }, _minecraftParser);
            
            
                var process = await _minecraftRunner.RunAsync(minecraft);
                
        }
        catch (Exception ex)
        {
            Log.Error($"Error during running minecraft!");
            Log.Error(ex.Message.ToString());
            foreach(var str in ex.StackTrace.Split("at "))
                Log.Error(str);
        }

        var t = 1;
    }
    public async Task LaunchGame()
    {
        
    }
}