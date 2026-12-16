using UninstallTools;
using UninstallTools.Junk;
using UninstallTools.Junk.Confidence;
using UninstallTools.Junk.Containers;

using VR.BulkUninstaller.Core.Helpers;
using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Services.Orphans
{
    /// <summary>
    /// Orphaned folders outside Program Files: data folders (ProgramData, AppData) and game saves whose name matches no
    /// installed app, and Steam library folders no manifest refers to. Data folders are only preselected when empty;
    /// saves never are. Program Files itself stays with BCU's <see cref="ProgramFilesOrphans"/>.
    /// </summary>
    public sealed class OrphanFolderScanner
    {
        private const int ManyFiles = 100;
        private const int FileCountLimit = 2000;
        private static readonly TimeSpan RecentlyChanged = TimeSpan.FromDays(30);

        /// <summary>
        /// Windows and driver folders in ProgramData / AppData that belong to no app in the list.
        /// </summary>
        private static readonly HashSet<string> SkippedNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "Microsoft", "Packages", "Package Cache", "Temp", "Programs", "VirtualStore", "D3DSCache", "CrashDumps",
            "ConnectedDevicesPlatform", "Comms", "PeerDistRepub", "Publishers", "SoftwareDistribution", "ssh", "USOPrivate",
            "USOShared", "WindowsHolographicDevices", "regid.1991-06.com.microsoft", "PlaceholderTileLogoFolder", "IconCache",
            "History", "Application Data", "Desktop", "Documents", "Start Menu", "Templates", "Favorites", "Microsoft_Corporation",
            "MicrosoftEdge", "Windows", "Windows Defender", "Windows Security Health", "Intel", "AMD", "NVIDIA", "NVIDIA Corporation",
            "Realtek", "Dolby", "DTS", "Waves", "Logs", "Diagnosis", "Device Stage", "dbg", "Sandbox", "Python", "pip", "npm",
            "npm-cache", "nvm", "NuGet", "Steam",
        };

        private readonly ITextProvider texts;
        private readonly CancellationToken cancellationToken;
        private AppNameIndex names = new([]);
        private List<string> installLocations = [];

        public OrphanFolderScanner(ITextProvider texts, CancellationToken cancellationToken)
        {
            this.texts = texts;
            this.cancellationToken = cancellationToken;
        }

        public IReadOnlyList<IJunkResult> Find(IReadOnlyList<ApplicationUninstallerEntry> installed, OrphanLocations locations)
        {
            this.names = new(installed.SelectMany(entry => new[] { entry.DisplayNameTrimmed, entry.PublisherTrimmed, entry.DisplayName }));
            this.installLocations = [.. installed
                .SelectMany(entry => new[] { entry.InstallLocation, entry.UninstallerLocation })
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .Distinct(StringComparer.OrdinalIgnoreCase)];

            var results = new List<IJunkResult>();
            var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            this.ScanData(results, locations, OrphanLocations.ProgramData, Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
            this.ScanData(results, locations, OrphanLocations.AppDataRoaming, roaming);
            this.ScanData(results, locations, OrphanLocations.AppDataLocal, local);
            this.ScanData(results, locations, OrphanLocations.AppDataLocalLow, Path.Combine(profile, "AppData", "LocalLow"));

            if (locations.HasFlag(OrphanLocations.GameSaves))
            {
                var source = this.Source(OrphanLocations.GameSaves);
                this.ScanFolder(results, source, Path.Combine(profile, "Saved Games"), true);
                this.ScanFolder(results, source, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Games"), true);
            }

            if (locations.HasFlag(OrphanLocations.SteamLibraries))
                this.ScanSteam(results);

            return results;
        }

        private void ScanData(List<IJunkResult> results, OrphanLocations wanted, OrphanLocations location, string root)
        {
            if (wanted.HasFlag(location))
                this.ScanFolder(results, this.Source(location), root, false);
        }

        private OrphanSource Source(OrphanLocations location)
        {
            return new(this.texts.Get("Orphan_Cat_" + location));
        }

        private void ScanFolder(List<IJunkResult> results, OrphanSource source, string root, bool saves)
        {
            if (!Directory.Exists(root))
                return;

            foreach (var folder in SafeDirectories(new DirectoryInfo(root)))
            {
                this.cancellationToken.ThrowIfCancellationRequested();

                if (this.IsSkipped(folder))
                    continue;

                var content = FolderContent.Read(folder, FileCountLimit);
                var junk = new FileSystemJunk(folder, null, source);

                if (content.FileCount == 0)
                {
                    junk.Confidence.Add(ConfidenceRecords.IsEmptyFolder);

                    if (!content.HasSubdirectories)
                        junk.Confidence.Add(ConfidenceRecords.FolderHasNoSubdirectories);

                    results.Add(junk);

                    continue;
                }

                junk.Confidence.Add(new ConfidenceRecord(1, this.texts.Get("Orphan_Reason_NoApp")));
                junk.Confidence.Add(content.HasExecutables ? ConfidenceRecords.ExecutablesArePresent : ConfidenceRecords.FilesArePresent);

                if (content.FileCount > ManyFiles)
                    junk.Confidence.Add(ConfidenceRecords.ManyFilesArePresent);

                if (DateTime.Now - content.LastWrite < RecentlyChanged)
                    junk.Confidence.Add(new ConfidenceRecord(-3, this.texts.Get("Orphan_Reason_Recent")));

                // Saves are precious and their folder names rarely match the game: at most "unsure", never checked.
                var raw = junk.Confidence.GetRawConfidence();
                if (saves && raw > 1)
                    junk.Confidence.Add(new ConfidenceRecord(1 - raw, this.texts.Get("Orphan_Reason_Saves")));

                results.Add(junk);
            }
        }

        private bool IsSkipped(DirectoryInfo folder)
        {
            if (SkippedNames.Contains(folder.Name) || folder.Name.StartsWith("Microsoft.", StringComparison.OrdinalIgnoreCase))
                return true;

            if ((folder.Attributes & (FileAttributes.System | FileAttributes.ReparsePoint)) != 0)
                return true;

            if (UninstallToolsGlobalConfig.IsSystemDirectory(folder) || UninstallToolsGlobalConfig.IsKnownFolder(folder))
                return true;

            if (this.installLocations.Any(location => TargetFolders.IsInside(folder.FullName, location) || TargetFolders.IsInside(location, folder.FullName)))
                return true;

            return this.names.IsUsed(folder.Name);
        }

        /// <summary>
        /// steamapps\common folders, and workshop content / shader caches by app id, that no appmanifest refers to.
        /// </summary>
        private void ScanSteam(List<IJunkResult> results)
        {
            var source = this.Source(OrphanLocations.SteamLibraries);
            var reason = this.texts.Get("Orphan_Reason_NoManifest");

            foreach (var library in SteamLibraryReader.GetLibraries())
            {
                var steamApps = Path.Combine(library, "steamapps");
                var manifests = SafeFiles(steamApps, "appmanifest_*.acf")
                    .Select(file => SteamLibraryReader.ParseManifest(ReadText(file)))
                    .ToList();

                var installDirs = manifests.Select(manifest => manifest.InstallDir).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var appIds = manifests.Select(manifest => manifest.AppId).ToHashSet(StringComparer.Ordinal);

                // A library with no manifests at all is more likely unreadable than empty: leave it alone.
                if (manifests.Count == 0)
                    continue;

                this.AddSteamOrphans(results, source, reason, Path.Combine(steamApps, "common"), folder => installDirs.Contains(folder.Name));
                this.AddSteamOrphans(results, source, reason, Path.Combine(steamApps, "workshop", "content"), folder => appIds.Contains(folder.Name));
                this.AddSteamOrphans(results, source, reason, Path.Combine(steamApps, "shadercache"), folder => appIds.Contains(folder.Name));
            }
        }

        private void AddSteamOrphans(List<IJunkResult> results, OrphanSource source, string reason, string root, Func<DirectoryInfo, bool> isKnown)
        {
            if (!Directory.Exists(root))
                return;

            foreach (var folder in SafeDirectories(new DirectoryInfo(root)))
            {
                this.cancellationToken.ThrowIfCancellationRequested();

                if (isKnown(folder))
                    continue;

                var content = FolderContent.Read(folder, FileCountLimit);
                var junk = new FileSystemJunk(folder, null, source);
                junk.Confidence.Add(new ConfidenceRecord(3, reason));

                if (content.FileCount == 0)
                    junk.Confidence.Add(ConfidenceRecords.IsEmptyFolder);
                else if (content.HasExecutables)
                    junk.Confidence.Add(new ConfidenceRecord(-2, ConfidenceRecords.ExecutablesArePresent.Reason));

                results.Add(junk);
            }
        }

        private static IEnumerable<DirectoryInfo> SafeDirectories(DirectoryInfo root)
        {
            try
            {
                return root.GetDirectories();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                return [];
            }
        }

        private static IEnumerable<string> SafeFiles(string folder, string pattern)
        {
            try
            {
                return Directory.GetFiles(folder, pattern);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                return [];
            }
        }

        private static string ReadText(string file)
        {
            try
            {
                return File.ReadAllText(file);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return string.Empty;
            }
        }
    }
}
