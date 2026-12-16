using Microsoft.Extensions.DependencyInjection;

using VR.BcuReforged.UI.Helpers;
using VR.BcuReforged.UI.Views;
using VR.BcuReforged.ViewModels;
using VR.BcuReforged.ViewModels.Helpers;
using VR.BcuReforged.ViewModels.Interfaces;

namespace VR.BcuReforged.UI.Services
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
