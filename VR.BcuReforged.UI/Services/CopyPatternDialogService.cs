using Microsoft.Extensions.DependencyInjection;

using VR.BcuReforged.Models;
using VR.BcuReforged.UI.Helpers;
using VR.BcuReforged.UI.Views;
using VR.BcuReforged.ViewModels;
using VR.BcuReforged.ViewModels.Helpers;
using VR.BcuReforged.ViewModels.Interfaces;

namespace VR.BcuReforged.UI.Services
{
    public class CopyPatternDialogService : ICopyPatternDialogService
    {
        private readonly IServiceProvider services;

        public CopyPatternDialogService(IServiceProvider services)
        {
            this.services = services;
        }

        public void Show(IReadOnlyList<InstalledApp> apps)
        {
            if (apps.Count == 0)
                return;

            var viewModel = this.services.GetRequiredService<CopyPatternViewModel>();
            viewModel.Load(apps);

            new CopyPatternWindow(viewModel) { Owner = DialogOwner.Get() }.ShowDialog();
        }
    }
}
