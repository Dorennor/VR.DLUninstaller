using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Helpers
{
    public static class SourceNames
    {
        /// <summary>
        /// Order of the sources in the filter pane: the common ones first, "Other" last.
        /// </summary>
        public static IReadOnlyList<AppSource> DisplayOrder { get; } =
        [
            AppSource.Registry,
            AppSource.Msi,
            AppSource.Steam,
            AppSource.Store,
            AppSource.Chocolatey,
            AppSource.Scoop,
            AppSource.Oculus,
            AppSource.Script,
            AppSource.WindowsFeature,
            AppSource.WindowsUpdate,
            AppSource.Orphan,
            AppSource.Unknown,
        ];

        public static string Get(AppSource source)
        {
            switch (source)
            {
                case AppSource.Registry:
                    return "Installer";

                case AppSource.Msi:
                    return "MSI";

                case AppSource.Store:
                    return "Store";

                case AppSource.WindowsFeature:
                    return "Windows feature";

                case AppSource.WindowsUpdate:
                    return "Windows update";

                case AppSource.Orphan:
                    return "Orphaned folder";

                case AppSource.Unknown:
                    return "Other";

                default:
                    return source.ToString();
            }
        }
    }
}
