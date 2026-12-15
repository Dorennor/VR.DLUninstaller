using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;
using VR.BulkUninstaller.Core.Models.Settings;

namespace VR.BulkUninstaller.Core.Helpers
{
    /// <summary>
    /// The app list filter: visibility toggles, hidden sources, size and install date ranges, then the search text.
    /// </summary>
    public static class AppFilter
    {
        private const long Mb = 1024L * 1024;

        public static bool Matches(InstalledApp app, FilterSettings filters, string? search, DateTime today)
        {
            if (!filters.ShowSystemComponents && app.IsSystemComponent)
                return false;

            if (!filters.ShowUpdates && (app.IsUpdate || app.Source == AppSource.WindowsUpdate))
                return false;

            if (!filters.ShowProtected && app.IsProtected)
                return false;

            if (filters.HiddenSources.Contains(app.Source))
                return false;

            if (!MatchesSize(app.SizeBytes, filters.Size))
                return false;

            if (!MatchesDate(app.InstallDate, filters.InstallDate, today))
                return false;

            return MatchesSearch(app, search);
        }

        public static bool MatchesSearch(InstalledApp app, string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return true;

            var text = search.Trim();

            return app.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)
                || app.Publisher.Contains(text, StringComparison.CurrentCultureIgnoreCase)
                || app.InstallLocation.Contains(text, StringComparison.CurrentCultureIgnoreCase);
        }

        private static bool MatchesSize(long? size, SizeFilter filter)
        {
            switch (filter)
            {
                case SizeFilter.Over100Mb:
                    return size >= 100 * Mb;

                case SizeFilter.Over1Gb:
                    return size >= 1024 * Mb;

                case SizeFilter.Over10Gb:
                    return size >= 10 * 1024 * Mb;

                case SizeFilter.Unknown:
                    return size is null;

                default:
                    return true;
            }
        }

        private static bool MatchesDate(DateTime? date, DateFilter filter, DateTime today)
        {
            switch (filter)
            {
                case DateFilter.Last7Days:
                    return date >= today.AddDays(-7);

                case DateFilter.Last30Days:
                    return date >= today.AddDays(-30);

                case DateFilter.LastYear:
                    return date >= today.AddYears(-1);

                case DateFilter.OlderThanYear:
                    return date < today.AddYears(-1);

                case DateFilter.Unknown:
                    return date is null;

                default:
                    return true;
            }
        }
    }
}
