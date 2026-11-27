using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Models
{
    /// <summary>
    /// Represents the model of informtion about assembly 
    /// </summary>
    public class AssemblyModel
    {
        /// <summary>
        /// Gets or sets the name of assembly
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the core version 
        /// </summary>
        public string CoreVersion { get; set; }

        /// <summary>
        /// Gets or sets the core URL
        /// </summary>
        public string CoreURL { get; set; }

        /// <summary>
        /// Gets or sets the Modpack version 
        /// </summary>
        public string ModpackVersion { get; set; }

        /// <summary>
        /// Gets or sets the Modpack URL
        /// </summary>
        public string ModpackURL { get; set; }

        /// <summary>
        /// Gets or sets the Resources version 
        /// </summary>
        public string ResourcesVersion { get; set; }

        /// <summary>
        /// Gets or sets the Resources URL
        /// </summary>
        public string ResourcesURL { get; set; }

        /// <summary>
        /// Gets or sets the base game version
        /// </summary>
        public string ProfileId { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is AssemblyModel model &&
                   Name == model.Name &&
                   CoreVersion == model.CoreVersion &&
                   CoreURL == model.CoreURL &&
                   ModpackVersion == model.ModpackVersion &&
                   ModpackURL == model.ModpackURL &&
                   ResourcesVersion == model.ResourcesVersion &&
                   ResourcesURL == model.ResourcesURL &&
                   ProfileId == model.ProfileId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, CoreVersion, CoreURL, ModpackVersion, ModpackURL, ResourcesVersion, ResourcesURL, ProfileId);
        }

        public static bool operator ==(AssemblyModel? left, AssemblyModel? right)
        {
            return EqualityComparer<AssemblyModel>.Default.Equals(left, right);
        }

        public static bool operator !=(AssemblyModel? left, AssemblyModel? right)
        {
            return !(left == right);
        }
    }
}
