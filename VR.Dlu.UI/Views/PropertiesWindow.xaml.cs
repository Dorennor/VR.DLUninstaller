using System.Windows;

using VR.Dlu.UI.Helpers;
using VR.Dlu.ViewModels;
using VR.Dlu.ViewModels.Helpers;

namespace VR.Dlu.UI.Views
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
