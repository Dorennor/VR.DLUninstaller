using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Interfaces
{
    public interface IOrphanScopeDialogService
    {
        /// <summary>
        /// Asks where to look for orphaned folders; null when cancelled.
        /// </summary>
        OrphanLocations? Pick(OrphanLocations current);
    }
}
