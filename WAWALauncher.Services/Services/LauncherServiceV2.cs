using MinecraftLaunch.Base.Enums;
using MinecraftLaunch.Base.Models.Game;
using MinecraftLaunch.Base.Models.Network;
using MinecraftLaunch.Components.Authenticator;
using MinecraftLaunch.Components.Installer;
using MinecraftLaunch.Components.Parser;
using MinecraftLaunch.Extensions;
using MinecraftLaunch.Launch;
using MinecraftLaunch.Utilities;
using Serilog;
using Serilog.Events;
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
            var javas = await JavaUtil.EnumerableJavaAsync().ToListAsync();
            foreach (var java in javas)
            {
                Log.Information($"Java: {java}");
            }

            //var minecrafts = await VanillaInstaller.EnumerableMinecraftAsync();
            //
            //var mc = minecrafts.First(x => x.McVersion == "1.21.1");
            //var installer = VanillaInstaller.Create(CommonConstants.GetDefaultMinecraftInstallationPath, mc);
            //var imc = await installer.InstallAsync();
            
            var latestForge = (await ForgeInstaller.EnumerableForgeAsync("1.21.1", true)
                ).FirstOrDefault();
//
            var installer =
                ForgeInstaller.Create(CommonConstants.GetDefaultMinecraftInstallationPath, 
                    javas.First().JavaPath, 
                    latestForge, "wawaclassic-1.21.1");
//
            var mc = await installer.InstallAsync();
            
            _minecraftParser = $"{CommonConstants.GetDefaultMinecraftInstallationPath}";
            Log.Information("Enumerating minecraft instances");
            _minecraftParser.GetMinecrafts().ForEach(x =>
            {
                Log.Information($"Id: {x.Id},  Version: {x.Version} at {x.MinecraftFolderPath}");
            });
            var minecraft = _minecraftParser.GetMinecraft(_minecraftParser.GetMinecrafts().First(x => x.Id.Contains("neoforge")).Id);
            Log.Information("Creating user...");
            var account = new OfflineAuthenticator().Authenticate("DEBUG");
            Log.Information($"User created. Type: {account.Type}, Name: {account.Name}, UUID: {account.Uuid}");
            Log.Information($"Getting information about java");
            
            var usedJava = javas.First();
            var jvmArgs = new List<string>();
            //jvmArgs.Add(@"-DignoreList=client-extra,1.21.1.jar,neoforge-21.1.233-universal.jar,client-1.21.1-20240808.144430-slim.jar,client-1.21.1-20240808.144430-extra.jar,neoforge-21.1.233-client.jar,client-1.21.1-20240808.144430-srg.jar");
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
                JvmArguments = jvmArgs,
            }, _minecraftParser);

            
            
                var process = await _minecraftRunner.CreateProcessAsync(minecraft);
                process.OutputLogReceived += ProcessOnOutputLogReceived;
                process.Started += ProcessOnStarted;
                process.Exited += ProcessOnExited;
                
                process.Start();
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

    private void ProcessOnExited(object? sender, EventArgs e)
    {
        Log.Information($"Game process exited,");
    }

    private void ProcessOnStarted(object? sender, EventArgs e)
    {
        Log.Information("Game started.");
    }

    private void ProcessOnOutputLogReceived(object? sender, LogReceivedEventArgs e)
    {
        switch (e.Data.LogLevel)
        {
            case MinecraftLogLevel.Fatal:
                Log.Fatal(e.Data.SourceText);
                break;
            
            case MinecraftLogLevel.Error:
                Log.Error(e.Data.SourceText);
                break;
            
            case MinecraftLogLevel.Warning:
                Log.Warning(e.Data.SourceText);
                break;
            
            case MinecraftLogLevel.Info:
                Log.Information(e.Data.SourceText);
                break;
            
            case MinecraftLogLevel.Debug:
                Log.Debug(e.Data.SourceText);
                break;
            
            case MinecraftLogLevel.StackTrace:
                Log.Write(LogEventLevel.Debug, e.Data.SourceText);
                break;
            
            case MinecraftLogLevel.Exception:
                Log.Write(LogEventLevel.Debug, e.Data.SourceText);
                break;
            
            default:
                Log.Debug($"[CLL] {e.Data.SourceText}");
                break;
        }
    }

    public async Task LaunchGame()
    {
        
    }
}