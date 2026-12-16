using Microsoft.Extensions.DependencyInjection;

using VR.Dlu.Models;
using VR.Dlu.UI.Helpers;
using VR.Dlu.UI.Views;
using VR.Dlu.ViewModels;
using VR.Dlu.ViewModels.Helpers;
using VR.Dlu.ViewModels.Interfaces;

namespace VR.Dlu.UI.Services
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
