using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Core.Interfaces
{
    /// <summary>
    /// File menu exports (BCU): app data, a batch uninstall script, a PowerShell remove script for Store apps.
    /// </summary>
    public interface IAppExporter
    {
        /// <summary>
        /// Writes the apps by the file's extension: .xml = BCU's format (all properties), .csv, .json.
        /// </summary>
        void ExportData(IReadOnlyList<InstalledApp> apps, string path);

        /// <summary>
        /// One command per app: the quiet one when possible, otherwise the normal one (BCU behaviour).
        /// </summary>
        IReadOnlyList<string> CreateBatchScript(IReadOnlyList<InstalledApp> apps);

        /// <summary>
        /// Remove-AppxPackage lines for the Store apps; other apps are skipped.
        /// </summary>
        IReadOnlyList<string> CreateStoreRemoveScript(IReadOnlyList<InstalledApp> apps);
    }
}
