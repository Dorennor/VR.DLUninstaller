using System.Reflection;

using Klocman.Localising;

using UninstallTools;
using UninstallTools.Lists;

using VR.BulkUninstaller.Core.Helpers;
using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;
using VR.BulkUninstaller.Core.Models.Lists;
using VR.BulkUninstaller.Core.Models.Settings;
using VR.BulkUninstaller.Core.Models.Storage;

namespace VR.BulkUninstaller.Core.Services
{
    /// <summary>
    /// Uses BCU's own UninstallList for reading, writing and matching, so lists made in BCU (and for BCU-console) work
    /// here unchanged.
    /// </summary>
    public class UninstallListService : IUninstallListService
    {
        private static readonly Lazy<IReadOnlyList<ListTarget>> AllTargets = new(ReadTargets);

        public UninstallListService(AppPaths paths)
        {
            this.DefaultListPath = Path.Combine(paths.BaseDirectory, "Default.bcul");
        }

        public string DefaultListPath { get; }

        public IReadOnlyList<ListTarget> Targets => AllTargets.Value;

        public UninstallListDocument Load(string path)
        {
            var list = UninstallList.ReadFromFile(path);

            return new UninstallListDocument { Filters = [.. list.Filters.Select(FromBcu)] };
        }

        public void Save(UninstallListDocument list, string path)
        {
            ToBcu(list).SaveToFile(path);
        }

        public Func<InstalledApp, bool> CreateMatcher(UninstallListDocument list)
        {
            var bcuList = ToBcu(list);

            return app => bcuList.TestEntry(app.Entry) == true;
        }

        public UninstallListDocument CreateEquivalent(FilterSettings filters, AppSearch search, string searchText)
        {
            var result = new UninstallListDocument();
            var text = searchText.Trim();

            if (text.Length == 0 || search.Invert)
                result.Filters.Add(IncludeAll());

            if (text.Length > 0)
            {
                foreach (var targetId in GetSearchTargetIds(search.Target))
                {
                    result.Filters.Add(new ListFilter
                    {
                        Name = text,
                        Exclude = search.Invert,
                        Conditions = [new ListCondition { Text = text, Comparison = search.Comparison, TargetId = targetId }],
                    });
                }
            }

            AddHidingFilters(result, filters);

            return result;
        }

        public ListFilter CreateFilterFor(InstalledApp app, bool exclude)
        {
            var name = app.Entry.DisplayName;

            return new ListFilter
            {
                Name = name,
                Exclude = exclude,
                Conditions =
                [
                    new ListCondition
                    {
                        Text = name,
                        Comparison = SearchComparison.Equals,
                        TargetId = nameof(ApplicationUninstallerEntry.DisplayName),
                    },
                ],
            };
        }

        private static void AddHidingFilters(UninstallListDocument result, FilterSettings filters)
        {
            if (filters.HideMicrosoft)
            {
                result.Filters.Add(Exclude("Published by Microsoft", "Microsoft", nameof(ApplicationUninstallerEntry.Publisher),
                    SearchComparison.Contains));
            }

            if (!filters.ShowProtected)
                result.Filters.Add(ExcludeFlag("Protected apps", nameof(ApplicationUninstallerEntry.IsProtected), true));

            if (!filters.ShowSystemComponents)
                result.Filters.Add(ExcludeFlag("System components", nameof(ApplicationUninstallerEntry.SystemComponent), true));

            if (!filters.ShowUpdates)
                result.Filters.Add(ExcludeFlag("Updates", nameof(ApplicationUninstallerEntry.IsUpdate), true));

            if (!filters.ShowTweaks)
                result.Filters.Add(ExcludeFlag("Tweaks", nameof(ApplicationUninstallerEntry.IsScriptTweak), true));

            if (!filters.ShowInvalid)
                result.Filters.Add(ExcludeFlag("Missing uninstaller", nameof(ApplicationUninstallerEntry.IsValid), false));

            foreach (var source in filters.HiddenSources)
            {
                if (source == AppSource.Orphan)
                {
                    result.Filters.Add(ExcludeFlag("Orphaned apps", nameof(ApplicationUninstallerEntry.IsOrphaned), true));
                    continue;
                }

                if (GetUninstallerKind(source) is { } kind)
                {
                    result.Filters.Add(Exclude(source.ToString(), kind.ToString(), nameof(ApplicationUninstallerEntry.UninstallerKind),
                        SearchComparison.Equals));
                }
            }
        }

        /// <summary>
        /// Sources that are one BCU uninstaller kind; installer / script / unknown apps cannot be told apart in a list.
        /// </summary>
        private static UninstallerType? GetUninstallerKind(AppSource source)
        {
            switch (source)
            {
                case AppSource.Msi:
                    return UninstallerType.Msiexec;

                case AppSource.Steam:
                    return UninstallerType.Steam;

                case AppSource.Store:
                    return UninstallerType.StoreApp;

                case AppSource.Chocolatey:
                    return UninstallerType.Chocolatey;

                case AppSource.Oculus:
                    return UninstallerType.Oculus;

                case AppSource.WindowsFeature:
                    return UninstallerType.WindowsFeature;

                case AppSource.WindowsUpdate:
                    return UninstallerType.WindowsUpdate;

                default:
                    return null;
            }
        }

        private static IEnumerable<string> GetSearchTargetIds(SearchTarget target)
        {
            switch (target)
            {
                case SearchTarget.Name:
                    return [nameof(ApplicationUninstallerEntry.DisplayName)];

                case SearchTarget.Publisher:
                    return [nameof(ApplicationUninstallerEntry.Publisher)];

                case SearchTarget.Version:
                    return [nameof(ApplicationUninstallerEntry.DisplayVersion)];

                case SearchTarget.InstallLocation:
                    return [nameof(ApplicationUninstallerEntry.InstallLocation)];

                case SearchTarget.UninstallCommand:
                    return [nameof(ApplicationUninstallerEntry.UninstallString), nameof(ApplicationUninstallerEntry.QuietUninstallString)];

                case SearchTarget.RegistryKey:
                    return [nameof(ApplicationUninstallerEntry.RegistryKeyName)];

                case SearchTarget.ProductCode:
                    return [nameof(ApplicationUninstallerEntry.BundleProviderKey)];

                case SearchTarget.Default:
                    return
                    [
                        nameof(ApplicationUninstallerEntry.DisplayName),
                        nameof(ApplicationUninstallerEntry.Publisher),
                        nameof(ApplicationUninstallerEntry.InstallLocation),
                    ];

                default:
                    return [string.Empty];
            }
        }

        /// <summary>
        /// BCU's "Include all": no app is orphaned "!", inverted.
        /// </summary>
        private static ListFilter IncludeAll()
        {
            return new ListFilter
            {
                Name = "Include all",
                Conditions =
                [
                    new ListCondition
                    {
                        Text = "!",
                        Comparison = SearchComparison.Equals,
                        TargetId = nameof(ApplicationUninstallerEntry.IsOrphaned),
                        Invert = true,
                    },
                ],
            };
        }

        private static ListFilter Exclude(string name, string text, string targetId, SearchComparison comparison)
        {
            return new ListFilter
            {
                Name = name,
                Exclude = true,
                Conditions = [new ListCondition { Text = text, Comparison = comparison, TargetId = targetId }],
            };
        }

        private static ListFilter ExcludeFlag(string name, string targetId, bool value)
        {
            return Exclude(name, value.ToString(), targetId, SearchComparison.Equals);
        }

        private static ListFilter FromBcu(Filter filter)
        {
            return new ListFilter
            {
                Name = filter.Name ?? string.Empty,
                Exclude = filter.Exclude,
                Enabled = filter.Enabled,
                Conditions = [.. filter.ComparisonEntries.Select(FromBcu)],
            };
        }

        private static ListCondition FromBcu(FilterCondition condition)
        {
            return new ListCondition
            {
                Text = condition.FilterText ?? string.Empty,
                Comparison = FromBcu(condition.ComparisonMethod),
                TargetId = condition.TargetPropertyId,
                Invert = condition.InvertResults,
                Enabled = condition.Enabled,
            };
        }

        private static UninstallList ToBcu(UninstallListDocument list)
        {
            return new UninstallList(list.Filters.Select(ToBcu));
        }

        private static Filter ToBcu(ListFilter filter)
        {
            var conditions = filter.Conditions.Select(condition => new FilterCondition(condition.Text, ToBcu(condition.Comparison), condition.TargetId)
            {
                InvertResults = condition.Invert,
                Enabled = condition.Enabled,
            });

            return new Filter(filter.Name, filter.Exclude, [.. conditions]) { Enabled = filter.Enabled };
        }

        private static SearchComparison FromBcu(ComparisonMethod method)
        {
            switch (method)
            {
                case ComparisonMethod.Any:
                    return SearchComparison.AnyWord;

                case ComparisonMethod.Equals:
                    return SearchComparison.Equals;

                case ComparisonMethod.StartsWith:
                    return SearchComparison.StartsWith;

                case ComparisonMethod.EndsWith:
                    return SearchComparison.EndsWith;

                case ComparisonMethod.Regex:
                    return SearchComparison.Regex;

                default:
                    return SearchComparison.Contains;
            }
        }

        private static ComparisonMethod ToBcu(SearchComparison comparison)
        {
            switch (comparison)
            {
                case SearchComparison.AnyWord:
                    return ComparisonMethod.Any;

                case SearchComparison.Equals:
                    return ComparisonMethod.Equals;

                case SearchComparison.StartsWith:
                    return ComparisonMethod.StartsWith;

                case SearchComparison.EndsWith:
                    return ComparisonMethod.EndsWith;

                case SearchComparison.Regex:
                    return ComparisonMethod.Regex;

                default:
                    return ComparisonMethod.Contains;
            }
        }

        /// <summary>
        /// The same properties BCU offers ([ComparisonTarget] on ApplicationUninstallerEntry), with its localised names.
        /// </summary>
        private static IReadOnlyList<ListTarget> ReadTargets()
        {
            var properties = typeof(ApplicationUninstallerEntry)
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(property => property.GetCustomAttributes(false).Any(attribute => attribute.GetType().Name == "ComparisonTargetAttribute"));

            var targets = new List<ListTarget>();

            foreach (var property in properties)
            {
                IReadOnlyList<string> choices = [];

                if (property.PropertyType == typeof(bool))
                    choices = [bool.TrueString, bool.FalseString];
                else if (property.PropertyType.IsEnum)
                    choices = [.. Enum.GetNames(property.PropertyType).Order()];

                targets.Add(new ListTarget(property.Name, property.GetLocalisedName(), choices));
            }

            return [.. targets.OrderBy(target => target.Name, StringComparer.CurrentCultureIgnoreCase)];
        }
    }
}
