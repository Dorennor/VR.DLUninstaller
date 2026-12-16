using Microsoft.Extensions.DependencyInjection;

using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Helpers;
using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.ViewModels;
using VR.BulkUninstaller.Views;

namespace VR.BulkUninstaller.Services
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
