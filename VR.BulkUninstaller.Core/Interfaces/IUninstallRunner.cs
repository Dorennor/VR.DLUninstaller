using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Core.Interfaces
{
    public interface IUninstallRunner
    {
        /// <summary>
        /// Starts uninstalling the apps one by one. Protected and invalid entries are marked and skipped.
        /// </summary>
        IUninstallSession Start(IReadOnlyList<InstalledApp> targets, bool preferQuiet);
    }
}
