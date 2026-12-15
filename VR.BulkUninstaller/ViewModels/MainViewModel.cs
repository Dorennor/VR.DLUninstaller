using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IAppCatalog appCatalog;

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

        // Hidden by default, as in BCU: Windows parts, Windows/KB updates and apps marked as not removable.
        [ObservableProperty]
        private bool showSystemComponents;

        [ObservableProperty]
        private bool showUpdates;

        [ObservableProperty]
        private bool showProtected;

        public MainViewModel(IAppCatalog appCatalog)
        {
            this.appCatalog = appCatalog;
            this.AppsView = CollectionViewSource.GetDefaultView(this.Apps);
            this.AppsView.Filter = this.FilterApp;
            this.AppsView.SortDescriptions.Add(new(nameof(AppItemViewModel.Name), ListSortDirection.Ascending));
        }

        public string ApplicationTitle => "Bulk Uninstaller";

        public ObservableCollection<AppItemViewModel> Apps { get; } = [];

        public ICollectionView AppsView { get; }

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

                this.UpdateStatus();
            }
            finally
            {
                this.IsLoading = false;
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            this.RefreshView();
        }

        partial void OnShowSystemComponentsChanged(bool value)
        {
            this.RefreshView();
        }

        partial void OnShowUpdatesChanged(bool value)
        {
            this.RefreshView();
        }

        partial void OnShowProtectedChanged(bool value)
        {
            this.RefreshView();
        }

        private void RefreshView()
        {
            this.AppsView.Refresh();
            this.UpdateStatus();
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

            if (!this.ShowSystemComponents && app.App.IsSystemComponent)
                return false;

            if (!this.ShowUpdates && (app.App.IsUpdate || app.Source == AppSource.WindowsUpdate))
                return false;

            if (!this.ShowProtected && app.App.IsProtected)
                return false;

            if (string.IsNullOrWhiteSpace(this.SearchText))
                return true;

            return app.IsMatch(this.SearchText.Trim());
        }

        private void UpdateStatus()
        {
            var visible = this.AppsView.Cast<object>().Count();
            var checkedCount = this.Apps.Count(app => app.IsChecked);

            this.StatusText = $"{visible} of {this.Apps.Count} apps shown, {checkedCount} selected";
        }
    }
}
