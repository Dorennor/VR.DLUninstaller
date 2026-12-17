using System.Windows;

using VR.DLUninstaller.UI.Helpers;
using VR.DLUninstaller.ViewModels;

namespace VR.DLUninstaller.UI.Views
{
    public partial class PropertiesWindow
    {
        public PropertiesWindow(PropertiesViewModel viewModel)
        {
            this.DataContext = viewModel;
            this.InitializeComponent();
            HorizontalWheel.Attach(this);
        }

        private void OnCloseClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}