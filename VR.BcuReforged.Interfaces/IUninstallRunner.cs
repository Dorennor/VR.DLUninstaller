using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Core.Interfaces
{
    public interface IUninstallRunner
    {
        /// <summary>
        /// Starts uninstalling the apps in the given order (one or several at a time, per settings). Protected and invalid entries are marked and skipped.
        /// </summary>
        IUninstallSession Start(IReadOnlyList<UninstallRequest> requests);
    }
}
