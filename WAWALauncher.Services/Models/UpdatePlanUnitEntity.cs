using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Models
{
    /// <summary>
    /// Represents the update plan unit.
    /// </summary>
    /// <remarks>Represents a single executable unit of an update plan. Keep in mind: unit is immutable.</remarks>
    public class UpdatePlanUnitEntity
    {
        /// <summary>
        /// Gets the type of updating asset.
        /// </summary>
        public AssetType AssetType { get; }

        /// <summary>
        /// Gets the value whether the update plan processor should clean the destination folder.
        /// </summary>
        public bool CleanupBeforeUpdate { get; }

        /// <summary>
        /// Gets the value whether says that given unit should be executed or not. 
        /// </summary>
        public bool UpdateRequired { get; } = true;

        /// <summary>
        /// Gets the name of file of given asset.
        /// </summary>
        public string ArchiveFileName { get;}

        /// <summary>
        /// Gets the URL link to download the asset.
        /// </summary>
        public string URL { get; }

        private UpdatePlanUnitEntity(
            AssetType type,
            bool cleanupBeforeUpdate,
            bool updateRequired,
            string archiveFileName,
            string url)
        {
            AssetType = type;
            CleanupBeforeUpdate = cleanupBeforeUpdate;
            UpdateRequired = updateRequired;
            ArchiveFileName = archiveFileName;
            URL = url;
        }

        public UpdatePlanUnitEntity(AssetType type, bool cleanupBeforeUpdate, string archiveFileName, string URL) : 
            this(type, cleanupBeforeUpdate, true, archiveFileName, URL)
        {

        }

        /// <summary>
        /// Sets the given unit as required.
        /// </summary>
        /// <param name="isRequired">If true - unit is required. False otherwise.</param>
        /// <returns>New update plan.</returns>
        public UpdatePlanUnitEntity AsRequired(bool isRequired = true)
        {
            return new UpdatePlanUnitEntity(AssetType, CleanupBeforeUpdate, isRequired, ArchiveFileName, URL);
        }

        /// <summary>
        /// Sets the value whether says that destination folder should be cleaned.
        /// </summary>
        /// <param name="isNeeded">If true - destination folder should be cleaned before installation. False otherwise.</param>
        /// <returns>New update plan.</returns>
        public UpdatePlanUnitEntity WithCleanup(bool isNeeded = true)
        {
            return new UpdatePlanUnitEntity(AssetType, isNeeded, UpdateRequired, ArchiveFileName, URL);
        }
    } 
}
