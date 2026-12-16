using System.Windows;

using Microsoft.Extensions.DependencyInjection;

using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.ViewModels;
using VR.BulkUninstaller.Views;

namespace VR.BulkUninstaller.Services
{
    public class SettingsDialogService : ISettingsDialogService
    {
        private readonly IServiceProvider serviceProvider;

        public SettingsDialogService(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public bool Show()
        {
            var viewModel = this.serviceProvider.GetRequiredService<SettingsViewModel>();
            var window = new SettingsWindow(viewModel) { Owner = Application.Current.MainWindow };

            return window.ShowDialog() == true && viewModel.ScanChanged;
        }
    }
}
