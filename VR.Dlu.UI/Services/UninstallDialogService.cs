using Microsoft.Extensions.DependencyInjection;

using VR.Dlu.Models;
using VR.Dlu.Models.Enums;
using VR.Dlu.UI.Helpers;
using VR.Dlu.UI.Views;
using VR.Dlu.ViewModels;
using VR.Dlu.ViewModels.Helpers;
using VR.Dlu.ViewModels.Interfaces;

namespace VR.Dlu.UI.Services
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
