using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Core.Interfaces
{
    /// <summary>
    /// A running uninstall of several apps, one after another.
    /// </summary>
    public interface IUninstallSession : IDisposable
    {
        IReadOnlyList<UninstallTaskItem> Items { get; }

        bool IsFinished { get; }

        /// <summary>
        /// Raised from a worker thread whenever a status changes.
        /// </summary>
        event EventHandler? Changed;

        /// <summary>
        /// Stops waiting for the current uninstaller (it keeps running if it is a visible one) and moves on.
        /// </summary>
        void SkipCurrent();

        /// <summary>
        /// No further uninstallers are started; the current one finishes.
        /// </summary>
        void StopAfterCurrent();

        /// <summary>
        /// Apps that are really gone (see <see cref="Helpers.LeftoverTargetRule"/>) and should get a leftover search.
        /// </summary>
        IReadOnlyList<InstalledApp> GetLeftoverTargets();
    }
}
