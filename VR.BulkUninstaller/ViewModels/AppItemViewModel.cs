using CommunityToolkit.Mvvm.ComponentModel;

using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;
using VR.BulkUninstaller.Helpers;

namespace VR.BulkUninstaller.ViewModels
{
    /// <summary>
    /// One row of the app list. The check state lives here, not in the grid, so filtering, sorting and grouping can't lose it.
    /// </summary>
    public partial class AppItemViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool isChecked;

        public AppItemViewModel(InstalledApp app)
        {
            this.App = app;
            this.SizeText = SizeFormatter.Format(app.SizeBytes);
        }

        public InstalledApp App { get; }

        public string Name => this.App.Name;

        public string Publisher => this.App.Publisher;

        public string Version => this.App.Version;

        public DateTime? InstallDate => this.App.InstallDate;

        public bool IsInstallDateFromFiles => this.App.InstallDateSource == InstallDateSource.FileTime;

        public long SizeBytes => this.App.SizeBytes ?? -1;

        public string SizeText { get; }

        public AppSource Source => this.App.Source;

        public string InstallLocation => this.App.InstallLocation;

        public bool IsMatch(string search)
        {
            return this.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase)
                || this.Publisher.Contains(search, StringComparison.CurrentCultureIgnoreCase)
                || this.InstallLocation.Contains(search, StringComparison.CurrentCultureIgnoreCase);
        }
    }
}
