using VR.MassPackagePurger.ViewModels;

namespace VR.MassPackagePurger.UI.Views
{
    public partial class SetupWindow
    {
        public SetupWindow(SetupViewModel viewModel)
        {
            this.DataContext = viewModel;
            this.InitializeComponent();
            viewModel.CloseRequested += (_, _) => this.Close();
        }
    }
}