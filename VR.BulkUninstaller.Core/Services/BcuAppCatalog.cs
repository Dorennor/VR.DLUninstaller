using Klocman.IO;
using Klocman.Tools;

using UninstallTools;
using UninstallTools.Factory;

using VR.BulkUninstaller.Core.Helpers;
using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Core.Services
{
    /// <summary>
    /// App list from the BCU core (<see cref="ApplicationUninstallerFactory"/>), mapped to <see cref="InstalledApp"/>.
    /// </summary>
    public class BcuAppCatalog : IAppCatalog
    {
        private const string InstallDateValueName = "InstallDate";

        private readonly IInstallDateResolver installDateResolver;

        public BcuAppCatalog(IInstallDateResolver installDateResolver)
        {
            this.installDateResolver = installDateResolver;
        }

        public Task<IReadOnlyList<InstalledApp>> LoadAsync(IProgress<CatalogProgress>? progress, CancellationToken cancellationToken)
        {
            // The BCU factory is synchronous and slow (it starts helper processes), so it runs off the UI thread.
            return Task.Run(() => this.Load(progress, cancellationToken), cancellationToken);
        }

        private IReadOnlyList<InstalledApp> Load(IProgress<CatalogProgress>? progress, CancellationToken cancellationToken)
        {
            ConfigureCore();

            var entries = ApplicationUninstallerFactory.GetUninstallerEntries(report =>
            {
                // BCU has no cancellation; an exception from the callback is how its own UI stops the scan.
                cancellationToken.ThrowIfCancellationRequested();
                progress?.Report(new(report.Message ?? string.Empty, report.Inner?.Message, report.CurrentCount, report.TotalCount));
            });

            var apps = new List<InstalledApp>(entries.Count);

            foreach (var entry in entries)
                apps.Add(this.Map(entry));

            return apps;
        }

        private static void ConfigureCore()
        {
            UninstallToolsGlobalConfig.AutoDetectCustomProgramFiles = true;
            UninstallToolsGlobalConfig.EnableAppInfoCache = false;
        }

        private InstalledApp Map(ApplicationUninstallerEntry entry)
        {
            var rawDate = ReadRawInstallDate(entry.RegistryPath);
            var date = this.installDateResolver.Resolve(entry.InstallDate, rawDate, entry.UninstallerFullFilename, entry.InstallLocation);

            return new(entry)
            {
                Name = entry.DisplayName,
                Publisher = entry.Publisher ?? string.Empty,
                Version = entry.DisplayVersion ?? string.Empty,
                InstallDate = date.Date,
                InstallDateSource = date.Source,
                SizeBytes = GetSizeBytes(entry.EstimatedSize),
                Source = AppSourceMapper.Map(entry.UninstallerKind, entry.IsOrphaned, entry.IsRegistered, entry.UninstallString),
                InstallLocation = entry.InstallLocation ?? string.Empty,
                UninstallString = entry.UninstallString ?? string.Empty,
                QuietUninstallString = entry.QuietUninstallString ?? string.Empty,
                RegistryPath = entry.RegistryPath ?? string.Empty,
                Is64Bit = entry.Is64Bit == MachineType.X64 || entry.Is64Bit == MachineType.ARM64,
                IsProtected = entry.IsProtected,
                IsSystemComponent = entry.SystemComponent,
                IsUpdate = entry.IsUpdate,
                IsRegistered = entry.IsRegistered,
                HasStartupEntries = entry.StartupEntries?.Any() == true,
            };
        }

        private static long? GetSizeBytes(FileSize size)
        {
            if (size == FileSize.Empty)
                return null;

            return size.GetKbSize() * 1024;
        }

        private static string? ReadRawInstallDate(string? registryPath)
        {
            if (string.IsNullOrEmpty(registryPath))
                return null;

            try
            {
                using var key = RegistryTools.OpenRegistryKey(registryPath, false, true);

                return key?.GetValue(InstallDateValueName) as string;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException or ArgumentException)
            {
                return null;
            }
        }
    }
}
