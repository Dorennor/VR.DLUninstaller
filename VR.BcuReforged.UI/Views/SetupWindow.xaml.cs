using VR.BcuReforged.ViewModels;

namespace VR.BcuReforged.UI.Views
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
