using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models.Settings;
using VR.BulkUninstaller.Core.Models.Storage;

namespace VR.BulkUninstaller.Core.Services
{
    /// <summary>
    /// Built-in list + Settings.ProtectedPaths, plus marker files: Vortex writes "__vortex_staging_folder" into every staging
    /// folder and "vortex.deployment*.json" into every folder it deploys mods to. BCU once offered a Vortex Fallout 4 folder
    /// as a leftover; these checks make that impossible.
    /// </summary>
    public class ProtectedPaths : IProtectedPaths
    {
        private const string VortexStagingMarker = "__vortex_staging_folder";
        private const string VortexDeploymentPattern = "vortex.deployment*.json";

        private readonly AppSettings settings;
        private readonly List<KeyValuePair<string, string>> builtIn;

        public ProtectedPaths(AppSettings settings, AppPaths appPaths)
        {
            this.settings = settings;

            var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            this.builtIn =
            [
                new(Path.Combine(roaming, "Vortex"), "Vortex data"),
                new(Path.Combine(local, "ModOrganizer"), "Mod Organizer 2 data"),
                new(Path.Combine(roaming, "ludusavi"), "Ludusavi settings"),
                new(appPaths.BaseDirectory, "this app"),
            ];
        }

        public IReadOnlyList<KeyValuePair<string, string>> BuiltIn => this.builtIn;

        public bool IsProtected(string path, out string reason)
        {
            reason = string.Empty;

            if (string.IsNullOrWhiteSpace(path))
                return false;

            var full = Normalize(path);

            foreach (var (protectedPath, why) in this.GetActiveFolders())
            {
                if (IsSameOrInside(full, protectedPath) || IsSameOrInside(protectedPath, full))
                {
                    reason = why;

                    return true;
                }
            }

            if (HasVortexMarker(full))
            {
                reason = "Vortex mod staging or deployment folder";

                return true;
            }

            return false;
        }

        internal static bool IsSameOrInside(string path, string folder)
        {
            if (path.Equals(folder, StringComparison.OrdinalIgnoreCase))
                return true;

            return path.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }

        private static string Normalize(string path)
        {
            try
            {
                return Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return path.TrimEnd(Path.DirectorySeparatorChar);
            }
        }

        /// <summary>
        /// The path itself, any parent, or a direct child carries a Vortex marker ("D:\Vortex Mods" holds staging folders).
        /// </summary>
        private static bool HasVortexMarker(string path)
        {
            try
            {
                for (var directory = new DirectoryInfo(path); directory is not null; directory = directory.Parent)
                {
                    if (HasMarkerFile(directory))
                        return true;
                }

                var target = new DirectoryInfo(path);

                if (!target.Exists)
                    return false;

                foreach (var child in target.EnumerateDirectories())
                {
                    if (HasMarkerFile(child))
                        return true;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                // Unreadable folder: no evidence of a marker here.
            }

            return false;
        }

        private static bool HasMarkerFile(DirectoryInfo directory)
        {
            if (!directory.Exists)
                return false;

            try
            {
                if (File.Exists(Path.Combine(directory.FullName, VortexStagingMarker)))
                    return true;

                return directory.EnumerateFiles(VortexDeploymentPattern).Any();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                return false;
            }
        }

        private IEnumerable<KeyValuePair<string, string>> GetActiveFolders()
        {
            foreach (var (path, why) in this.builtIn)
            {
                if (!this.settings.DisabledBuiltInProtectedPaths.Contains(path, StringComparer.OrdinalIgnoreCase))
                    yield return new(Normalize(path), why);
            }

            foreach (var path in this.settings.ProtectedPaths)
            {
                if (!string.IsNullOrWhiteSpace(path))
                    yield return new(Normalize(Environment.ExpandEnvironmentVariables(path)), "your protected folder");
            }
        }
    }
}
