using System.Windows;

using VR.BcuReforged.UI.Helpers;
using VR.BcuReforged.ViewModels;
using VR.BcuReforged.ViewModels.Helpers;

namespace VR.BcuReforged.UI.Views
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
