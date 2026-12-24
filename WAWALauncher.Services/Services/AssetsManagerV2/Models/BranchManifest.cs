using System.Text.Json.Serialization;
using MinecraftLaunch.Base.Enums;
using WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;

namespace WAWALauncher.Services.Services.Models;

/// <summary>
/// Represents the branch manifest which describes the concrete branch with its core version, modloader, and modpack.
/// </summary>
public class BranchManifest
{
    /// <summary>
    /// Gets or sets the branch version id.
    /// </summary>
    public string BranchId { get; set; }
    
    /// <summary>
    /// Gets or sets the modloader type.
    /// </summary>
    public ModloaderType ModloaderType { get; set; }

    /// <summary>
    /// Gets or sets the modloader version
    /// </summary>
    public string ModLoaderVersion { get; set; } = "latest";
    
    /// <summary>
    /// Gets or sets the modpack version.
    /// </summary>
    [JsonRequired]
    public string ModpackVersion { get; set; }
    
    /// <summary>
    /// Gets or sets the modpack url.
    /// </summary>
    [JsonRequired]
    public string ModpackUrl { get; set; }
    
    /// <summary>
    /// Gets or sets the resources version.
    /// </summary>
    public string ResourcesVersion { get; set; }
    
    /// <summary>
    /// Gets or sets the resources download url.
    /// </summary>
    public string ResourcesUrl { get; set; }
}