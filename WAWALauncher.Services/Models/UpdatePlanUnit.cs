using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Models
{
    public class UpdatePlanUnit
    {
        public AssetType AssetType { get; }
        public bool CleanupBeforeUpdate { get; }
        public bool UpdateRequired { get; } = true;
        public string ArchiveFileName { get;}
        public string URL { get; }

        private UpdatePlanUnit(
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

        public UpdatePlanUnit(AssetType type, bool cleanupBeforeUpdate, string archiveFileName, string URL) : 
            this(type, cleanupBeforeUpdate, true, archiveFileName, URL)
        {

        }


        public UpdatePlanUnit AsRequired(bool isRequired = true)
        {
            return new UpdatePlanUnit(AssetType, CleanupBeforeUpdate, isRequired, ArchiveFileName, URL);
        }

        public UpdatePlanUnit WithCleanup(bool isNeeded = true)
        {
            return new UpdatePlanUnit(AssetType, isNeeded, UpdateRequired, ArchiveFileName, URL);
        }
    } 
}
