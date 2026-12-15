using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Services
{
    /// <summary>
    /// BCU takes InstallDate as written and, when YYYYMMDD has a month over 12, silently retries it as YYYYDDMM. Squirrel apps
    /// (Discord...) write minutes instead of the month ("20262912"), which turns into a future date. Such values, future dates
    /// and dates before <see cref="EarliestPlausible"/> are rejected here, and the creation time of the app's files is used instead.
    /// </summary>
    public class InstallDateResolver : IInstallDateResolver
    {
        public static readonly DateTime EarliestPlausible = new(1995, 1, 1);

        private readonly IFileTimes fileTimes;
        private readonly TimeProvider timeProvider;

        public InstallDateResolver(IFileTimes fileTimes, TimeProvider timeProvider)
        {
            this.fileTimes = fileTimes;
            this.timeProvider = timeProvider;
        }

        public InstallDateResult Resolve(DateTime reported, string? rawRegistryValue, string? uninstallerPath, string? installLocation)
        {
            if (this.IsPlausible(reported) && !IsGuessedRegistryValue(rawRegistryValue))
                return new(reported, InstallDateSource.Reported);

            var fromUninstaller = this.fileTimes.GetFileCreationTime(uninstallerPath);

            if (fromUninstaller is { } uninstallerTime && this.IsPlausible(uninstallerTime))
                return new(uninstallerTime, InstallDateSource.FileTime);

            var fromFolder = this.fileTimes.GetDirectoryCreationTime(installLocation);

            if (fromFolder is { } folderTime && this.IsPlausible(folderTime))
                return new(folderTime, InstallDateSource.FileTime);

            return InstallDateResult.Unknown;
        }

        /// <summary>
        /// True for an 8-digit YYYYMMDD value whose month is not 1-12: BCU then guessed the order, and the result can't be trusted.
        /// </summary>
        internal static bool IsGuessedRegistryValue(string? raw)
        {
            if (raw is null || raw.Length != 8 || !raw.All(char.IsAsciiDigit))
                return false;

            var month = int.Parse(raw.AsSpan(4, 2));

            return month is < 1 or > 12;
        }

        private bool IsPlausible(DateTime date)
        {
            if (date < EarliestPlausible)
                return false;

            var tomorrow = this.timeProvider.GetLocalNow().Date.AddDays(1);

            return date < tomorrow;
        }
    }
}
