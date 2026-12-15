using UninstallTools;

using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models
{
    /// <summary>
    /// One installed app as the UI sees it. <see cref="Entry"/> is the BCU entry behind it, kept for uninstall and leftover search.
    /// </summary>
    public class InstalledApp
    {
        public InstalledApp(ApplicationUninstallerEntry entry)
        {
            this.Entry = entry;
        }

        public ApplicationUninstallerEntry Entry { get; }

        public required string Name { get; init; }

        public string Publisher { get; init; } = string.Empty;

        public string Version { get; init; } = string.Empty;

        public DateTime? InstallDate { get; init; }

        public InstallDateSource InstallDateSource { get; init; }

        /// <summary>
        /// Size in bytes, null when unknown.
        /// </summary>
        public long? SizeBytes { get; init; }

        public AppSource Source { get; init; }

        public string InstallLocation { get; init; } = string.Empty;

        public string UninstallString { get; init; } = string.Empty;

        public string QuietUninstallString { get; init; } = string.Empty;

        public string RegistryPath { get; init; } = string.Empty;

        public bool Is64Bit { get; init; }

        public bool IsProtected { get; init; }

        public bool IsSystemComponent { get; init; }

        public bool IsUpdate { get; init; }

        public bool IsRegistered { get; init; }

        public bool HasStartupEntries { get; init; }

        /// <summary>
        /// The app icon BCU extracted (from DisplayIcon or the main exe), null when it found none.
        /// </summary>
        public System.Drawing.Icon? Icon => this.Entry.GetIcon();
    }
}
