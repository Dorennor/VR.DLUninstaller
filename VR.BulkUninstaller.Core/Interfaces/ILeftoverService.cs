using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Core.Interfaces
{
    public interface ILeftoverService
    {
        /// <param name="targets">Apps that were removed.</param>
        /// <param name="allApps">The whole app list from before the uninstall; folders still used by other apps score lower.</param>
        Task<LeftoverSearchResult> FindAsync(IReadOnlyList<InstalledApp> targets, IReadOnlyList<InstalledApp> allApps,
            IProgress<CatalogProgress>? progress, CancellationToken cancellationToken);

        /// <summary>
        /// BCU "Clean up Program Files": folders in Program Files that belong to no installed app.
        /// </summary>
        Task<LeftoverSearchResult> FindProgramFilesOrphansAsync(IReadOnlyList<InstalledApp> allApps, CancellationToken cancellationToken);

        /// <summary>
        /// Backs up (registry → .reg) and deletes the items. Protected paths are checked again right before each deletion.
        /// </summary>
        Task<LeftoverRemovalResult> RemoveAsync(IReadOnlyList<LeftoverItem> items, IProgress<CatalogProgress>? progress,
            CancellationToken cancellationToken);
    }
}
