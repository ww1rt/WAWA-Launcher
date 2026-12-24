namespace WAWALauncher.Services.Services.AssetsManagerV2.Models.InstallationPlans;

public enum ModloaderType
{
    /// <summary>
    /// Initial or wrong loader.
    /// </summary>
    Unknown = 0,
    
    /// <summary>
    /// FML
    /// </summary>
    Forge = 1,
    
    /// <summary>
    /// Cauldron. NOT SUPPORTED.
    /// </summary>
    Cauldron = 2,
    
    /// <summary>
    /// LiteLoader. NOT SUPPORTED.
    /// </summary>
    LiteLoader = 3,
    
    /// <summary>
    /// Fabric.
    /// </summary>
    Fabric = 4,
    
    /// <summary>
    /// Quilt.
    /// </summary>
    Quilt = 5,
    
    /// <summary>
    /// Neoforge. Can be installed through the forge installer.
    /// </summary>
    NeoForge = 6,
    
    /// <summary>
    /// Optifine.
    /// </summary>
    OptiFine = 7,
    
    /// <summary>
    /// Composite.
    /// </summary>
    Composite = 8,
}