using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Interfaces
{
    public interface ILeftoverService
    {
        /// <param name="targets">Apps that were removed.</param>
        /// <param name="allApps">The whole app list from before the uninstall; folders still used by other apps score lower.</param>
        Task<LeftoverSearchResult> FindAsync(IReadOnlyList<InstalledApp> targets, IReadOnlyList<InstalledApp> allApps,
            IProgress<CatalogProgress>? progress, CancellationToken cancellationToken);

        /// <summary>
        /// BCU "Clean up Program Files", extended: folders in the chosen locations that belong to no installed app.
        /// </summary>
        Task<LeftoverSearchResult> FindOrphansAsync(IReadOnlyList<InstalledApp> allApps, OrphanLocations locations, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes the items, exporting registry items to .reg first when <paramref name="backupRegistry"/> is set. Protected paths are checked again right before each deletion.
        /// </summary>
        Task<LeftoverRemovalResult> RemoveAsync(IReadOnlyList<LeftoverItem> items, bool backupRegistry, IProgress<CatalogProgress>? progress,
            CancellationToken cancellationToken);
    }
}
