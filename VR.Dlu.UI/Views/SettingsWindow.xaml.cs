using VR.Dlu.ViewModels;

namespace VR.Dlu.UI.Views
{
    public partial class SettingsWindow
    {
        public SettingsWindow(SettingsViewModel viewModel)
        {
            this.DataContext = viewModel;
            this.InitializeComponent();

            viewModel.CloseRequested += this.OnCloseRequested;
        }

        private void OnCloseRequested(object? sender, bool saved)
        {
            this.DialogResult = saved;
        }
    }
}
