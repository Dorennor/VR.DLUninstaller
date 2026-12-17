using Microsoft.Extensions.DependencyInjection;

using VR.DLUninstaller.Models;
using VR.DLUninstaller.UI.Helpers;
using VR.DLUninstaller.UI.Views;
using VR.DLUninstaller.ViewModels;
using VR.DLUninstaller.ViewModels.Interfaces;

namespace VR.DLUninstaller.UI.Services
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