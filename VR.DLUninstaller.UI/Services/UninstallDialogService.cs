using Microsoft.Extensions.DependencyInjection;

using VR.DLUninstaller.Models;
using VR.DLUninstaller.Models.Enums;
using VR.DLUninstaller.UI.Helpers;
using VR.DLUninstaller.UI.Views;
using VR.DLUninstaller.ViewModels;
using VR.DLUninstaller.ViewModels.Interfaces;

namespace VR.DLUninstaller.UI.Services
{
    public class UninstallDialogService : IUninstallDialogService
    {
        private readonly IServiceProvider serviceProvider;

        public UninstallDialogService(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public bool Run(IReadOnlyList<InstalledApp> targets, IReadOnlyList<InstalledApp> allApps, bool preferQuiet)
        {
            return this.Show(viewModel => viewModel.Initialize(targets, allApps, preferQuiet));
        }

        public bool RunManual(IReadOnlyList<InstalledApp> targets, IReadOnlyList<InstalledApp> allApps)
        {
            return this.Show(viewModel => viewModel.InitializeManual(targets, allApps));
        }

        public bool RunOrphanCleanup(IReadOnlyList<InstalledApp> allApps, OrphanLocations locations)
        {
            return this.Show(viewModel => viewModel.InitializeOrphanCleanup(allApps, locations));
        }

        private bool Show(Action<UninstallViewModel> initialize)
        {
            using var viewModel = this.serviceProvider.GetRequiredService<UninstallViewModel>();
            initialize(viewModel);

            var window = new UninstallWindow(viewModel) { Owner = DialogOwner.Get() };
            window.ShowDialog();

            return viewModel.ChangedAnything;
        }
    }
}