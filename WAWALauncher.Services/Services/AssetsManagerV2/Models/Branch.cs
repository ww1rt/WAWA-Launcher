namespace WAWALauncher.Services.Services.Models;

/// <summary>
/// Represents the project definition element in projects manifest.
/// </summary>
public class Branch
{
    /// <summary>
    /// gets or sets the branch version id. Same as minecraft versionId.
    /// </summary>
    public string BranchId { get; set; }
    
    /// <summary>
    /// Gets or sets the pretty branch name.
    /// </summary>
    public string BranchName { get; set; }
    
    /// <summary>
    /// Gets or sets the branch manifest url.
    /// </summary>
    public string BranchManifestUrl { get; set; }
}