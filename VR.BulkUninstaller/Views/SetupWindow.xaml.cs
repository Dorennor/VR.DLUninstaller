using Wpf.Ui.Appearance;

using VR.BulkUninstaller.ViewModels;

namespace VR.BulkUninstaller.Views
{
    public partial class SetupWindow
    {
        public SetupWindow(SetupViewModel viewModel)
        {
            this.DataContext = viewModel;
            this.InitializeComponent();
            viewModel.CloseRequested += (_, _) => this.Close();

            // On the first run this is the application's main window, and WPF-UI repaints that one with its own
            // background on every theme change: ours goes back on top.
            this.Loaded += (_, _) => this.UseAppBackground();
            ApplicationThemeManager.Changed += this.OnThemeChanged;
            this.Closed += (_, _) => ApplicationThemeManager.Changed -= this.OnThemeChanged;
        }

        private void OnThemeChanged(ApplicationTheme currentApplicationTheme, System.Windows.Media.Color systemAccent)
        {
            // After WPF-UI has finished its own repaint.
            this.Dispatcher.BeginInvoke(this.UseAppBackground);
        }

        private void UseAppBackground()
        {
            this.SetResourceReference(BackgroundProperty, "AppBackgroundBrush");
        }
    }
}
