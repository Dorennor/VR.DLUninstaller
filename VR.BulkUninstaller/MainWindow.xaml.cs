using System.Windows;

using VR.BulkUninstaller.ViewModels;

namespace VR.BulkUninstaller
{
    public partial class MainWindow
    {
        private readonly MainViewModel viewModel;

        public MainWindow(MainViewModel viewModel)
        {
            this.viewModel = viewModel;
            this.DataContext = viewModel;
            this.InitializeComponent();
            this.Loaded += this.OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= this.OnLoaded;
            await this.viewModel.ReloadCommand.ExecuteAsync(null);
        }
    }
}
