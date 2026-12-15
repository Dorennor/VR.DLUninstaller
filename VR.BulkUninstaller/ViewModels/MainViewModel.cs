using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using VR.BulkUninstaller.Core.Helpers;
using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;
using VR.BulkUninstaller.Core.Models.Settings;
using VR.BulkUninstaller.Helpers;
using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.Models;

namespace VR.BulkUninstaller.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IAppCatalog appCatalog;
        private readonly ISettingsStore settingsStore;
        private readonly IShellService shellService;
        private readonly TimeProvider timeProvider;
        private bool isRestoringFilters;

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string progressText = string.Empty;

        [ObservableProperty]
        private string progressDetail = string.Empty;

        [ObservableProperty]
        private double progressValue;

        [ObservableProperty]
        private bool isProgressIndeterminate = true;

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private string statusText = string.Empty;

        [ObservableProperty]
        private int checkedCount;

        [ObservableProperty]
        private AppItemViewModel? selectedApp;

        // Hidden by default, as in BCU: Windows parts, Windows/KB updates and apps marked as not removable.
        [ObservableProperty]
        private bool showSystemComponents;

        [ObservableProperty]
        private bool showUpdates;

        [ObservableProperty]
        private bool showProtected;

        [ObservableProperty]
        private ChoiceOption<SizeFilter> selectedSizeFilter;

        [ObservableProperty]
        private ChoiceOption<DateFilter> selectedDateFilter;

        [ObservableProperty]
        private ChoiceOption<AppTheme> selectedTheme;

        [ObservableProperty]
        private bool showFilterPane;

        [ObservableProperty]
        private bool showDetailsPane;

        public MainViewModel(IAppCatalog appCatalog, ISettingsStore settingsStore, IShellService shellService, TimeProvider timeProvider)
        {
            this.appCatalog = appCatalog;
            this.settingsStore = settingsStore;
            this.shellService = shellService;
            this.timeProvider = timeProvider;
            this.Settings = settingsStore.Load();

            this.AppsView = CollectionViewSource.GetDefaultView(this.Apps);
            this.AppsView.Filter = this.FilterApp;
            this.AppsView.SortDescriptions.Add(new(nameof(AppItemViewModel.Name), ListSortDirection.Ascending));

            foreach (var source in SourceNames.DisplayOrder)
                this.SourceFilters.Add(this.CreateSourceFilter(source));

            this.selectedSizeFilter = this.SizeFilterOptions[0];
            this.selectedDateFilter = this.DateFilterOptions[0];
            this.selectedTheme = this.ThemeOptions[0];
            this.RestoreFromSettings();
        }

        public string ApplicationTitle => "Bulk Uninstaller";

        public AppSettings Settings { get; }

        public ObservableCollection<AppItemViewModel> Apps { get; } = [];

        public ICollectionView AppsView { get; }

        /// <summary>
        /// Only sources that have apps are shown in the filter pane.
        /// </summary>
        public ObservableCollection<SourceFilterViewModel> SourceFilters { get; } = [];

        public IReadOnlyList<ChoiceOption<SizeFilter>> SizeFilterOptions { get; } =
        [
            new(SizeFilter.Any, "Any size"),
            new(SizeFilter.Over100Mb, "Over 100 MB"),
            new(SizeFilter.Over1Gb, "Over 1 GB"),
            new(SizeFilter.Over10Gb, "Over 10 GB"),
            new(SizeFilter.Unknown, "Unknown size"),
        ];

        public IReadOnlyList<ChoiceOption<DateFilter>> DateFilterOptions { get; } =
        [
            new(DateFilter.Any, "Any time"),
            new(DateFilter.Last7Days, "Last 7 days"),
            new(DateFilter.Last30Days, "Last 30 days"),
            new(DateFilter.LastYear, "Last year"),
            new(DateFilter.OlderThanYear, "Older than a year"),
            new(DateFilter.Unknown, "Unknown date"),
        ];

        public IReadOnlyList<ChoiceOption<AppTheme>> ThemeOptions { get; } =
        [
            new(AppTheme.System, "System theme"),
            new(AppTheme.Dark, "Dark"),
            new(AppTheme.Light, "Light"),
        ];

        public void SaveSettings()
        {
            this.settingsStore.Save(this.Settings);
        }

        [RelayCommand]
        private async Task ReloadAsync()
        {
            if (this.IsLoading)
                return;

            this.IsLoading = true;
            this.IsProgressIndeterminate = true;
            this.ProgressText = "Looking for installed apps...";
            this.ProgressDetail = string.Empty;

            try
            {
                var progress = new Progress<CatalogProgress>(this.OnProgress);
                var apps = await this.appCatalog.LoadAsync(progress, CancellationToken.None);

                this.Apps.Clear();

                foreach (var app in apps)
                    this.Apps.Add(this.CreateItem(app));

                this.UpdateSourceCounts();
                this.RefreshView();
            }
            finally
            {
                this.IsLoading = false;
            }
        }

        [RelayCommand]
        private void CheckAllShown()
        {
            foreach (var app in this.AppsView.Cast<AppItemViewModel>())
                app.IsChecked = true;
        }

        [RelayCommand]
        private void UncheckAll()
        {
            foreach (var app in this.Apps)
                app.IsChecked = false;
        }

        [RelayCommand]
        private void ResetFilters()
        {
            this.isRestoringFilters = true;

            try
            {
                this.SearchText = string.Empty;
                this.ShowSystemComponents = false;
                this.ShowUpdates = false;
                this.ShowProtected = false;
                this.SelectedSizeFilter = this.SizeFilterOptions[0];
                this.SelectedDateFilter = this.DateFilterOptions[0];

                foreach (var filter in this.SourceFilters)
                    filter.IsChecked = true;
            }
            finally
            {
                this.isRestoringFilters = false;
            }

            this.StoreFilters();
            this.RefreshView();
        }

        [RelayCommand]
        private void OpenInstallFolder(AppItemViewModel? app)
        {
            if (app is not null)
                this.shellService.OpenFolder(app.InstallLocation);
        }

        [RelayCommand]
        private void OpenRegistryKey(AppItemViewModel? app)
        {
            if (app is not null)
                this.shellService.OpenRegistryKey(app.RegistryPath);
        }

        partial void OnSearchTextChanged(string value)
        {
            this.RefreshView();
        }

        partial void OnShowSystemComponentsChanged(bool value)
        {
            this.OnFilterChanged();
        }

        partial void OnShowUpdatesChanged(bool value)
        {
            this.OnFilterChanged();
        }

        partial void OnShowProtectedChanged(bool value)
        {
            this.OnFilterChanged();
        }

        partial void OnSelectedSizeFilterChanged(ChoiceOption<SizeFilter> value)
        {
            this.OnFilterChanged();
        }

        partial void OnSelectedDateFilterChanged(ChoiceOption<DateFilter> value)
        {
            this.OnFilterChanged();
        }

        partial void OnSelectedThemeChanged(ChoiceOption<AppTheme> value)
        {
            this.Settings.Theme = value.Value;
        }

        partial void OnShowFilterPaneChanged(bool value)
        {
            this.Settings.ShowFilterPane = value;
        }

        partial void OnShowDetailsPaneChanged(bool value)
        {
            this.Settings.ShowDetailsPane = value;
        }

        private void RestoreFromSettings()
        {
            this.isRestoringFilters = true;

            try
            {
                var filters = this.Settings.Filters;
                this.ShowSystemComponents = filters.ShowSystemComponents;
                this.ShowUpdates = filters.ShowUpdates;
                this.ShowProtected = filters.ShowProtected;
                this.SelectedSizeFilter = this.SizeFilterOptions.FirstOrDefault(o => o.Value == filters.Size) ?? this.SizeFilterOptions[0];
                this.SelectedDateFilter = this.DateFilterOptions.FirstOrDefault(o => o.Value == filters.InstallDate) ?? this.DateFilterOptions[0];
                this.SelectedTheme = this.ThemeOptions.FirstOrDefault(o => o.Value == this.Settings.Theme) ?? this.ThemeOptions[0];
                this.ShowFilterPane = this.Settings.ShowFilterPane;
                this.ShowDetailsPane = this.Settings.ShowDetailsPane;

                foreach (var filter in this.SourceFilters)
                    filter.IsChecked = !filters.HiddenSources.Contains(filter.Source);
            }
            finally
            {
                this.isRestoringFilters = false;
            }
        }

        private void OnFilterChanged()
        {
            if (this.isRestoringFilters)
                return;

            this.StoreFilters();
            this.RefreshView();
        }

        private void StoreFilters()
        {
            var filters = this.Settings.Filters;
            filters.ShowSystemComponents = this.ShowSystemComponents;
            filters.ShowUpdates = this.ShowUpdates;
            filters.ShowProtected = this.ShowProtected;
            filters.Size = this.SelectedSizeFilter.Value;
            filters.InstallDate = this.SelectedDateFilter.Value;
            filters.HiddenSources = [.. this.SourceFilters.Where(f => !f.IsChecked).Select(f => f.Source)];
        }

        private SourceFilterViewModel CreateSourceFilter(AppSource source)
        {
            var filter = new SourceFilterViewModel(source);
            filter.PropertyChanged += this.OnSourceFilterPropertyChanged;

            return filter;
        }

        private void OnSourceFilterPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SourceFilterViewModel.IsChecked))
                this.OnFilterChanged();
        }

        private void UpdateSourceCounts()
        {
            var counts = this.Apps.GroupBy(app => app.Source).ToDictionary(group => group.Key, group => group.Count());

            foreach (var filter in this.SourceFilters)
                filter.Count = counts.GetValueOrDefault(filter.Source);
        }

        private AppItemViewModel CreateItem(InstalledApp app)
        {
            var item = new AppItemViewModel(app);
            item.PropertyChanged += this.OnItemPropertyChanged;

            return item;
        }

        private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AppItemViewModel.IsChecked))
                this.UpdateStatus();
        }

        private void OnProgress(CatalogProgress report)
        {
            this.ProgressText = report.Message;
            this.ProgressDetail = report.Detail ?? string.Empty;

            if (report.Total <= 0)
            {
                this.IsProgressIndeterminate = true;

                return;
            }

            this.IsProgressIndeterminate = false;
            this.ProgressValue = 100.0 * report.Current / report.Total;
        }

        private bool FilterApp(object item)
        {
            if (item is not AppItemViewModel app)
                return false;

            var today = this.timeProvider.GetLocalNow().Date;

            return AppFilter.Matches(app.App, this.Settings.Filters, this.SearchText, today);
        }

        private void RefreshView()
        {
            this.AppsView.Refresh();
            this.UpdateStatus();
        }

        private void UpdateStatus()
        {
            var visible = this.AppsView.Cast<object>().Count();
            this.CheckedCount = this.Apps.Count(app => app.IsChecked);
            this.StatusText = $"{visible} of {this.Apps.Count} apps shown, {this.CheckedCount} selected";
        }
    }
}
