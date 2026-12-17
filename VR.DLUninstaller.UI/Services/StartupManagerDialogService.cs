using System.Windows;

using Microsoft.Extensions.DependencyInjection;

using VR.DLUninstaller.UI.Views;
using VR.DLUninstaller.ViewModels;
using VR.DLUninstaller.ViewModels.Interfaces;

namespace VR.DLUninstaller.UI.Services
{
    public class StartupManagerDialogService : IStartupManagerDialogService
    {
        private readonly IServiceProvider services;

        public StartupManagerDialogService(IServiceProvider services)
        {
            this.services = services;
        }

        public bool Show()
        {
            var viewModel = this.services.GetRequiredService<StartupManagerViewModel>();
            var window = new StartupManagerWindow(viewModel);

            if (Application.Current.MainWindow is { IsVisible: true } owner)
                window.Owner = owner;

            window.ShowDialog();

            return viewModel.ChangedAnything;
        }
    }
}