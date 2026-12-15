using System.Globalization;
using System.Windows.Media;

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

        /// <summary>
        /// Size relative to the biggest app in the list (0..1), drawn as a bar in the Size column.
        /// </summary>
        [ObservableProperty]
        private double sizeRatio;

        private ImageSource? icon;
        private bool isIconLoaded;

        public AppItemViewModel(InstalledApp app)
        {
            this.App = app;
            this.SizeText = SizeFormatter.Format(app.SizeBytes);
            this.SourceName = SourceNames.Get(app.Source);
            this.InstallDateDetails = GetInstallDateDetails(app);
        }

        public InstalledApp App { get; }

        /// <summary>
        /// Converted on first use, so only rows that get shown pay for it.
        /// </summary>
        public ImageSource? Icon
        {
            get
            {
                if (!this.isIconLoaded)
                {
                    this.icon = IconConverter.ToImageSource(this.App.Icon);
                    this.isIconLoaded = true;
                }

                return this.icon;
            }
        }

        public bool HasIcon => this.Icon is not null;

        /// <summary>
        /// First letter of the name, shown on the placeholder tile of apps without an icon.
        /// </summary>
        public string Initial
        {
            get
            {
                var letter = this.Name.FirstOrDefault(char.IsLetterOrDigit);

                if (letter == default)
                    return "?";

                return char.ToUpperInvariant(letter).ToString();
            }
        }

        public Brush SourceBrush => SourceColors.Get(this.App.Source);

        public Brush SourceSoftBrush => SourceColors.GetSoft(this.App.Source);

        public string Name => this.App.Name;

        public string Publisher => this.App.Publisher;

        public string Version => this.App.Version;

        public DateTime? InstallDate => this.App.InstallDate;

        /// <summary>
        /// Date with where it came from, for the details pane.
        /// </summary>
        public string InstallDateDetails { get; }

        /// <summary>
        /// Sort key: unknown sizes go below every known one.
        /// </summary>
        public long SizeBytes => this.App.SizeBytes ?? -1;

        public string SizeText { get; }

        public AppSource Source => this.App.Source;

        public string SourceName { get; }

        public string InstallLocation => this.App.InstallLocation;

        public string UninstallString => this.App.UninstallString;

        public string QuietUninstallString => this.App.QuietUninstallString;

        public string RegistryPath => this.App.RegistryPath;

        public bool HasInstallLocation => !string.IsNullOrEmpty(this.App.InstallLocation);

        public bool HasRegistryPath => !string.IsNullOrEmpty(this.App.RegistryPath);

        private static string GetInstallDateDetails(InstalledApp app)
        {
            if (app.InstallDate is not { } date)
                return "Unknown";

            var text = date.ToString("d", CultureInfo.CurrentCulture);

            if (app.InstallDateSource == InstallDateSource.FileTime)
                return text + " (from file dates: the app reported none or an impossible one)";

            return text;
        }
    }
}
