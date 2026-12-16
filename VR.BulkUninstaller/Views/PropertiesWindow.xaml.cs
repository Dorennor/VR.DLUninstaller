using System.Windows;

using VR.BulkUninstaller.Helpers;
using VR.BulkUninstaller.ViewModels;

namespace VR.BulkUninstaller.Views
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
