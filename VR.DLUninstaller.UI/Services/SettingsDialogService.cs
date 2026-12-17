using System.Windows;

using Microsoft.Extensions.DependencyInjection;

using VR.DLUninstaller.UI.Views;
using VR.DLUninstaller.ViewModels;
using VR.DLUninstaller.ViewModels.Interfaces;

namespace VR.DLUninstaller.UI.Services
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