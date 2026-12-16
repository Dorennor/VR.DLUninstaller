using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models.Settings
{
    /// <summary>
    /// Leftover search and removal (BCU's junk settings).
    /// </summary>
    public class LeftoverSettings
    {
        public bool SearchAfterUninstall { get; set; } = true;

        /// <summary>
        /// Items at or above this confidence are checked in the review list.
        /// </summary>
        public LeftoverConfidence PreselectFrom { get; set; } = LeftoverConfidence.Good;

        /// <summary>
        /// Also lists items BCU rates as risky (shown unchecked).
        /// </summary>
        public bool ShowRisky { get; set; } = true;

        /// <summary>
        /// Exports registry leftovers to .reg files before deleting them (files always go to the Recycle Bin).
        /// </summary>
        public bool BackupRegistry { get; set; } = true;

        /// <summary>
        /// Folder for the .reg backups; empty = the app's data folder.
        /// </summary>
        public string BackupDirectory { get; set; } = string.Empty;

        /// <summary>
        /// Where Tools → Find orphaned folders looks (remembered between runs).
        /// </summary>
        public OrphanLocations OrphanLocations { get; set; } = OrphanLocations.All;
    }
}
