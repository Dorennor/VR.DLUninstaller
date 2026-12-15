using System.Diagnostics;
using System.Reflection;

using Klocman.IO;
using Klocman.Tools;

using UninstallTools;
using UninstallTools.Factory;

using VR.BulkUninstaller.Core.Helpers;
using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Storage;

namespace VR.BulkUninstaller.Core.Services
{
    /// <summary>
    /// App list from the BCU core (<see cref="ApplicationUninstallerFactory"/>), mapped to <see cref="InstalledApp"/>.
    /// </summary>
    public class BcuAppCatalog : IAppCatalog
    {
        private const string InstallDateValueName = "InstallDate";

        // Directory and registry work is IO-bound: on NVMe more threads per drive than BCU's 2 pay off.
        private const int MaxThreadsPerDrive = 8;

        private readonly IInstallDateResolver installDateResolver;
        private readonly AppPaths appPaths;

        public BcuAppCatalog(IInstallDateResolver installDateResolver, AppPaths appPaths)
        {
            this.installDateResolver = installDateResolver;
            this.appPaths = appPaths;
        }

        public Task<IReadOnlyList<InstalledApp>> LoadAsync(IProgress<CatalogProgress>? progress, CancellationToken cancellationToken)
        {
            // The BCU factory is synchronous and slow (it starts helper processes), so it runs off the UI thread.
            return Task.Run(() => this.Load(progress, cancellationToken), cancellationToken);
        }

        private IReadOnlyList<InstalledApp> Load(IProgress<CatalogProgress>? progress, CancellationToken cancellationToken)
        {
            ConfigureCore();

            // BCU reports each step's time through Trace ("[Performance] ..."); Logs\scan.log keeps the last scan.
            Directory.CreateDirectory(this.appPaths.LogsDirectory);
            using var log = new TextWriterTraceListener(Path.Combine(this.appPaths.LogsDirectory, "scan.log"));
            Trace.Listeners.Add(log);
            var stopwatch = Stopwatch.StartNew();
            var lastStep = string.Empty;

            // BCU asks Store, Steam, Windows features and Windows updates one after another on a single thread; the update
            // list alone takes ~5 s. Its entries (KB updates) never merge with others, so it runs here in parallel instead.
            var updatesTask = Task.Run(ScanWindowsUpdates, cancellationToken);

            try
            {
                var entries = ApplicationUninstallerFactory.GetUninstallerEntries(report =>
                {
                    // BCU has no cancellation; an exception from the callback is how its own UI stops the scan.
                    cancellationToken.ThrowIfCancellationRequested();

                    if (report.Message is { } step && step != lastStep)
                    {
                        Trace.WriteLine($"[Timing] {stopwatch.ElapsedMilliseconds} ms: {step}");
                        lastStep = step;
                    }

                    progress?.Report(new(report.Message ?? string.Empty, report.Inner?.Message, report.CurrentCount, report.TotalCount));
                });

                Trace.WriteLine($"[Timing] BCU scan: {stopwatch.ElapsedMilliseconds} ms, {entries.Count} entries");

                var updates = updatesTask.GetAwaiter().GetResult();
                Trace.WriteLine($"[Timing] With Windows updates: {stopwatch.ElapsedMilliseconds} ms, {updates.Count} updates");
                entries = [.. entries, .. updates];
                stopwatch.Restart();

                var apps = new List<InstalledApp>(entries.Count);

                foreach (var entry in entries)
                    apps.Add(this.Map(entry));

                Trace.WriteLine($"[Timing] Mapping: {stopwatch.ElapsedMilliseconds} ms");

                return apps;
            }
            finally
            {
                Trace.Flush();
                Trace.Listeners.Remove(log);
            }
        }

        private static void ConfigureCore()
        {
            UninstallToolsGlobalConfig.AutoDetectCustomProgramFiles = true;
            // No cache: every scan reads the real state (a cached size or path can be stale after an update).
            UninstallToolsGlobalConfig.EnableAppInfoCache = false;
            SetMaxThreadsPerDrive();
            UninstallToolsGlobalConfig.ScanWinUpdates = false;
        }

        private static IList<ApplicationUninstallerEntry> ScanWindowsUpdates()
        {
            var stopwatch = Stopwatch.StartNew();
            var updates = new WindowsUpdateFactory().GetUninstallerEntries(null);
            Trace.WriteLine($"[Timing] Windows updates (parallel): {stopwatch.ElapsedMilliseconds} ms");

            return updates;
        }

        /// <summary>
        /// BCU keeps this limit in an internal class, so it is set by reflection; if a BCU update renames it, its default stays.
        /// </summary>
        private static void SetMaxThreadsPerDrive()
        {
            var helpers = typeof(ApplicationUninstallerFactory).Assembly.GetType("UninstallTools.Factory.FactoryThreadedHelpers");
            var field = helpers?.GetField("MaxThreadsPerDrive", BindingFlags.Public | BindingFlags.Static);
            field?.SetValue(null, MaxThreadsPerDrive);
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
