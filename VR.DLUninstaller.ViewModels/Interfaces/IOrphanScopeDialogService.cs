using VR.DLUninstaller.Models.Enums;

namespace VR.DLUninstaller.ViewModels.Interfaces
{
    public interface IOrphanScopeDialogService
    {
        /// <summary>
        /// Asks where to look for orphaned folders; null when cancelled.
        /// </summary>
        OrphanLocations? Pick(OrphanLocations current);
    }
}