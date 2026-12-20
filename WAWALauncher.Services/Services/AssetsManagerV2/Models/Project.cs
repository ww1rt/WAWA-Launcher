namespace WAWALauncher.Services.Services.Models;

/// <summary>
/// Represents the project definition with its branches.
/// </summary>
public class Project
{
    /// <summary>
    /// Gets or sets the project global name.
    /// </summary>
    public string ProjectName { get; set; }
    
    /// <summary>
    /// Gets or sets the list of subprojects.
    /// </summary>
    public List<Branch> Branches { get; set; }
}