using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Interfaces
{
    public interface IUninstallDialogService
    {
        /// <summary>
        /// Runs the uninstall wizard (confirm → uninstall → leftovers) modally.
        /// </summary>
        /// <returns>True when something was removed, so the app list should be reloaded.</returns>
        bool Run(IReadOnlyList<InstalledApp> targets, IReadOnlyList<InstalledApp> allApps, bool preferQuiet);
    }
}
