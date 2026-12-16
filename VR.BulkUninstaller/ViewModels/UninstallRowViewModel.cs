using System.Windows.Media;

using CommunityToolkit.Mvvm.ComponentModel;

using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;
using VR.BulkUninstaller.Helpers;

namespace VR.BulkUninstaller.ViewModels
{
    /// <summary>
    /// One app in the uninstall wizard: how it looks in the list plus its live uninstall state.
    /// </summary>
    public partial class UninstallRowViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(StateText), nameof(StateBrush), nameof(IsRunning))]
        private UninstallState state = UninstallState.Waiting;

        [ObservableProperty]
        private string? error;

        [ObservableProperty]
        private bool isQuiet;

        /// <summary>
        /// Confirm step: unchecked rows are dropped when the uninstall starts (BCU's confirmation list).
        /// </summary>
        [ObservableProperty]
        private bool isIncluded = true;

        /// <summary>
        /// Confirm step: run this one quietly (only offered when it can be).
        /// </summary>
        [ObservableProperty]
        private bool wantQuiet;

        public UninstallRowViewModel(InstalledApp app)
        {
            this.App = app;
            this.Display = new(app);
        }

        public InstalledApp App { get; }

        public bool CanBeQuiet => this.App.CanUninstallQuietly;

        public AppItemViewModel Display { get; }

        public string StateText => StateStyles.GetText(this.State);

        public Brush StateBrush => StateStyles.GetBrush(this.State);

        public bool IsRunning => this.State == UninstallState.Uninstalling;

        public void Update(UninstallTaskItem item)
        {
            this.State = item.State;
            this.Error = item.Error;
            this.IsQuiet = item.IsQuiet;
        }
    }
}
