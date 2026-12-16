using System.Windows;

using Microsoft.Extensions.DependencyInjection;

using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.ViewModels;
using VR.BulkUninstaller.Views;

namespace VR.BulkUninstaller.Services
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

        public bool RunProgramFilesCleanup(IReadOnlyList<InstalledApp> allApps)
        {
            return this.Show(viewModel => viewModel.InitializeProgramFilesCleanup(allApps));
        }

        private bool Show(Action<UninstallViewModel> initialize)
        {
            using var viewModel = this.serviceProvider.GetRequiredService<UninstallViewModel>();
            initialize(viewModel);

            var window = new UninstallWindow(viewModel) { Owner = Application.Current.MainWindow };
            window.ShowDialog();

            return viewModel.ChangedAnything;
        }
    }
}
