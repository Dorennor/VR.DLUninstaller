using System.Windows;

using VR.MassPackagePurger.UI.Helpers;
using VR.MassPackagePurger.ViewModels;

namespace VR.MassPackagePurger.UI.Views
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