using UninstallTools.Uninstaller;

using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models
{
    /// <summary>
    /// One app in an uninstall run, a live view of the BCU task entry behind it.
    /// </summary>
    public class UninstallTaskItem
    {
        public UninstallTaskItem(InstalledApp app, BulkUninstallEntry entry)
        {
            this.App = app;
            this.Entry = entry;
        }

        public InstalledApp App { get; }

        public BulkUninstallEntry Entry { get; }

        public UninstallState State => Map(this.Entry.CurrentStatus);

        public bool IsQuiet => this.Entry.IsSilentPossible;

        public string? Error => this.Entry.CurrentError?.Message;

        internal static UninstallState Map(UninstallStatus status)
        {
            switch (status)
            {
                case UninstallStatus.Uninstalling:
                    return UninstallState.Uninstalling;

                case UninstallStatus.Completed:
                    return UninstallState.Completed;

                case UninstallStatus.Failed:
                    return UninstallState.Failed;

                case UninstallStatus.Skipped:
                    return UninstallState.Skipped;

                case UninstallStatus.Protected:
                    return UninstallState.Protected;

                case UninstallStatus.Invalid:
                    return UninstallState.Invalid;

                case UninstallStatus.Paused:
                    return UninstallState.Paused;

                default:
                    return UninstallState.Waiting;
            }
        }
    }
}
