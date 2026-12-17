using Microsoft.Extensions.DependencyInjection;

using VR.DLUninstaller.UI.Helpers;
using VR.DLUninstaller.UI.Views;
using VR.DLUninstaller.ViewModels;
using VR.DLUninstaller.ViewModels.Interfaces;

namespace VR.DLUninstaller.UI.Services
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

            var window = new PropertiesWindow(viewModel) { Owner = DialogOwner.Get() };

            window.ShowDialog();
        }
    }
}