using VR.Dlu.Models.Enums;

namespace VR.Dlu.ViewModels.Interfaces
{
    public interface IOrphanScopeDialogService
    {
        /// <summary>
        /// Asks where to look for orphaned folders; null when cancelled.
        /// </summary>
        OrphanLocations? Pick(OrphanLocations current);
    }
}
