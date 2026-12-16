using System.Globalization;
using System.Text;

using UninstallTools;
using UninstallTools.Junk;
using UninstallTools.Junk.Confidence;
using UninstallTools.Junk.Containers;

using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;
using VR.BulkUninstaller.Core.Models.Settings;
using VR.BulkUninstaller.Core.Models.Storage;
using VR.BulkUninstaller.Core.Services.Orphans;

namespace VR.BulkUninstaller.Core.Services
{
    /// <summary>
    /// Leftover search and removal on top of BCU's <see cref="JunkManager"/>, with the protected-folder filter in front of both.
    /// </summary>
    public class BcuLeftoverService : ILeftoverService
    {
        private readonly IProtectedPaths protectedPaths;
        private readonly AppPaths appPaths;
        private readonly AppSettings settings;
        private readonly TimeProvider timeProvider;
        private readonly ITextProvider texts;

        public BcuLeftoverService(IProtectedPaths protectedPaths, AppPaths appPaths, AppSettings settings, TimeProvider timeProvider,
            ITextProvider texts)
        {
            this.texts = texts;
            this.protectedPaths = protectedPaths;
            this.appPaths = appPaths;
            this.settings = settings;
            this.timeProvider = timeProvider;
        }

        public Task<LeftoverSearchResult> FindAsync(IReadOnlyList<InstalledApp> targets, IReadOnlyList<InstalledApp> allApps,
            IProgress<CatalogProgress>? progress, CancellationToken cancellationToken)
        {
            return Task.Run(() => this.Find(targets, allApps, progress, cancellationToken), cancellationToken);
        }

        public Task<LeftoverSearchResult> FindOrphansAsync(IReadOnlyList<InstalledApp> allApps, OrphanLocations locations, CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                var junk = new List<IJunkResult>();

                // As BCU: only apps whose registry key still exists count as installed.
                if (locations.HasFlag(OrphanLocations.ProgramFiles))
                    junk.AddRange(JunkManager.FindProgramFilesJunk([.. allApps.Select(app => app.Entry).Where(entry => entry.RegKeyStillExists())]));

                var scanner = new OrphanFolderScanner(this.texts, cancellationToken);
                junk.AddRange(scanner.Find([.. allApps.Select(app => app.Entry)], locations));

                return this.ToResult(junk);
            }, cancellationToken);
        }

        public Task<LeftoverRemovalResult> RemoveAsync(IReadOnlyList<LeftoverItem> items, bool backupRegistry, IProgress<CatalogProgress>? progress,
            CancellationToken cancellationToken)
        {
            return Task.Run(() => this.Remove(items, backupRegistry, progress, cancellationToken), cancellationToken);
        }

        internal static LeftoverKind GetKind(IJunkResult junk)
        {
            switch (junk)
            {
                case FileSystemJunk { Path: DirectoryInfo }:
                    return LeftoverKind.Folder;

                case FileSystemJunk:
                    return LeftoverKind.File;

                case RegistryValueJunk:
                    return LeftoverKind.RegistryValue;

                case RegistryKeyJunk:
                    return LeftoverKind.RegistryKey;

                case StartupJunkNode:
                    return LeftoverKind.Startup;

                case RunProcessJunk:
                    return LeftoverKind.Command;

                default:
                    return LeftoverKind.Other;
            }
        }

        private static LeftoverConfidence MapConfidence(ConfidenceLevel level)
        {
            switch (level)
            {
                case ConfidenceLevel.VeryGood:
                    return LeftoverConfidence.VeryGood;

                case ConfidenceLevel.Good:
                    return LeftoverConfidence.Good;

                case ConfidenceLevel.Questionable:
                    return LeftoverConfidence.Questionable;

                default:
                    return LeftoverConfidence.Bad;
            }
        }

        private static string DescribeReasons(ConfidenceCollection confidence)
        {
            var builder = new StringBuilder();

            foreach (var record in confidence.ConfidenceParts)
            {
                if (string.IsNullOrEmpty(record.Reason))
                    continue;

                var sign = string.Empty;

                if (record.Change > 0)
                    sign = "+";

                builder.AppendLine(CultureInfo.InvariantCulture, $"{sign}{record.Change}  {record.Reason}");
            }

            return builder.ToString().TrimEnd();
        }

        /// <summary>
        /// Commands first (they may need the files), then startup entries and services, then files and registry.
        /// </summary>
        private static int GetRemovalOrder(IJunkResult junk)
        {
            if (junk is RunProcessJunk)
                return 0;

            if (junk is StartupJunkNode)
                return 1;

            return 2;
        }

        private LeftoverSearchResult Find(IReadOnlyList<InstalledApp> targets, IReadOnlyList<InstalledApp> allApps,
            IProgress<CatalogProgress>? progress, CancellationToken cancellationToken)
        {
            var targetEntries = targets.Select(app => app.Entry).ToList();
            var targetSet = targetEntries.ToHashSet();

            // Other apps that are still installed: folders they use get a lower score.
            var remaining = allApps.Select(app => app.Entry).Where(entry => !targetSet.Contains(entry)).ToList();

            var junk = JunkManager.FindJunk(targetEntries, remaining, report =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                progress?.Report(new(report.Message ?? string.Empty, report.Inner?.Message, report.CurrentCount, report.TotalCount));
            });

            return this.ToResult(junk);
        }

        private LeftoverSearchResult ToResult(IEnumerable<IJunkResult> junk)
        {
            var items = new List<LeftoverItem>();
            var skipped = new List<string>();

            foreach (var result in junk)
            {
                var location = result.GetDisplayName();

                var confidence = MapConfidence(result.Confidence.GetConfidence());
                if (confidence == LeftoverConfidence.Bad && !this.settings.Leftovers.ShowRisky)
                    continue;

                if (result is FileSystemJunk fileJunk && this.protectedPaths.IsProtected(fileJunk.Path.FullName, out var reason))
                {
                    skipped.Add($"{location} ({reason})");

                    continue;
                }

                items.Add(new(result)
                {
                    // Orphans belong to no app: they are grouped by where they were found.
                    AppName = result.Application?.DisplayName ?? result.Source?.CategoryName ?? string.Empty,
                    Location = location,
                    Category = result.Source?.CategoryName ?? string.Empty,
                    Kind = GetKind(result),
                    Confidence = confidence,
                    Score = result.Confidence.GetRawConfidence(),
                    Reasons = DescribeReasons(result.Confidence),
                });
            }

            var sorted = items.OrderBy(item => item.AppName, StringComparer.CurrentCultureIgnoreCase)
                .ThenByDescending(item => item.Score)
                .ThenBy(item => item.Location, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return new(sorted, skipped);
        }

        private LeftoverRemovalResult Remove(IReadOnlyList<LeftoverItem> items, bool backupRegistry, IProgress<CatalogProgress>? progress,
            CancellationToken cancellationToken)
        {
            var stamp = this.timeProvider.GetLocalNow().ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture);
            var backupRoot = this.appPaths.BackupsDirectory;
            if (!string.IsNullOrWhiteSpace(this.settings.Leftovers.BackupDirectory))
                backupRoot = this.settings.Leftovers.BackupDirectory;

            var backupDirectory = Path.Combine(backupRoot, stamp);
            Directory.CreateDirectory(backupDirectory);

            var ordered = items.OrderBy(item => GetRemovalOrder(item.Junk)).ToList();
            var failed = new List<string>();
            var removed = 0;

            for (var index = 0; index < ordered.Count; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var item = ordered[index];
                progress?.Report(new("Removing leftovers...", item.Location, index, ordered.Count));

                // Checked again here: settings may have changed since the search, and a marker may have appeared.
                if (item.Junk is FileSystemJunk fileJunk && this.protectedPaths.IsProtected(fileJunk.Path.FullName, out var reason))
                {
                    failed.Add($"{item.Location}: protected ({reason})");

                    continue;
                }

                try
                {
                    // Files go to the Recycle Bin (BCU's Backup does nothing for them); registry items are exported to .reg.
                    if (backupRegistry)
                        item.Junk.Backup(backupDirectory);

                    if (!this.settings.Uninstall.Simulate)
                        item.Junk.Delete();

                    removed++;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    failed.Add($"{item.Location}: {ex.Message}");
                }
            }

            return new(removed, failed, backupDirectory);
        }
    }
}
