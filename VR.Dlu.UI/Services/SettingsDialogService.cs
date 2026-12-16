using System.Windows;

using Microsoft.Extensions.DependencyInjection;

using VR.Dlu.UI.Views;
using VR.Dlu.ViewModels;
using VR.Dlu.ViewModels.Interfaces;

namespace VR.Dlu.UI.Services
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
