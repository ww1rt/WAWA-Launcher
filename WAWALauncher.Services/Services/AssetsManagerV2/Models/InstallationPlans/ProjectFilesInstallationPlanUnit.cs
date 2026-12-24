namespace WAWALauncher.Services.Models;

/// <summary>
/// Represents the installation unit which describes the installation of project specific files
/// </summary>
public class ProjectFilesInstallationPlanUnit : InstallationPlanUnitBase
{
    public string ArchiveFileName { get; set; }
    
    public string URL { get; set; }
    
    public bool CleanupBeforeUpdate { get; set; }
}