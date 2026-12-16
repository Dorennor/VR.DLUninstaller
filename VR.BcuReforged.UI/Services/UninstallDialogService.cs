using Microsoft.Extensions.DependencyInjection;

using VR.BcuReforged.Models;
using VR.BcuReforged.Models.Enums;
using VR.BcuReforged.UI.Helpers;
using VR.BcuReforged.UI.Views;
using VR.BcuReforged.ViewModels;
using VR.BcuReforged.ViewModels.Helpers;
using VR.BcuReforged.ViewModels.Interfaces;

namespace VR.BcuReforged.UI.Services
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
