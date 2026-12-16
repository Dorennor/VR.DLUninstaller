using Microsoft.Extensions.DependencyInjection;

using VR.Dlu.UI.Helpers;
using VR.Dlu.UI.Views;
using VR.Dlu.ViewModels;
using VR.Dlu.ViewModels.Helpers;
using VR.Dlu.ViewModels.Interfaces;

namespace VR.Dlu.UI.Services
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
