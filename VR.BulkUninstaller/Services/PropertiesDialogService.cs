using System.Windows;

using Microsoft.Extensions.DependencyInjection;

using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.ViewModels;
using VR.BulkUninstaller.Views;

namespace VR.BulkUninstaller.Services
{
    public class PropertiesDialogService : IPropertiesDialogService
    {
        private readonly IServiceProvider services;

        public PropertiesDialogService(IServiceProvider services)
        {
            this.services = services;
        }

        public void Show(IReadOnlyList<AppItemViewModel> apps)
        {
            if (apps.Count == 0)
                return;

            var viewModel = this.services.GetRequiredService<PropertiesViewModel>();
            viewModel.Load(apps);

            var window = new PropertiesWindow(viewModel);
            if (Application.Current.MainWindow is { IsVisible: true } owner)
                window.Owner = owner;

            window.ShowDialog();
        }
    }
}
