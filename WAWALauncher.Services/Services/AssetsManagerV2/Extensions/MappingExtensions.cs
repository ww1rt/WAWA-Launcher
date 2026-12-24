using MinecraftLaunch.Base.Enums;
using WAWALauncher.Services.Models;
using WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;

namespace WAWALauncher.Services.Services.Extensions;

public static class MappingExtensions
{
    public static ModloaderType ToInnerType(this ModLoaderType type) => type switch
    {
        ModLoaderType.Forge => ModloaderType.Forge,
        ModLoaderType.Cauldron => ModloaderType.Cauldron,
        ModLoaderType.LiteLoader => ModloaderType.LiteLoader,
        ModLoaderType.Fabric => ModloaderType.Fabric,
        ModLoaderType.Quilt => ModloaderType.Quilt,
        ModLoaderType.NeoForge => ModloaderType.NeoForge,
        ModLoaderType.OptiFine => ModloaderType.OptiFine,
        _ => ModloaderType.Unknown,
    };
}