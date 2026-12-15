using System.Windows;
using System.Windows.Threading;

using Microsoft.Extensions.DependencyInjection;

using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models.Storage;
using VR.BulkUninstaller.Core.Services;
using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.Services;
using VR.BulkUninstaller.ViewModels;

namespace VR.BulkUninstaller
{
    public partial class App : Application
    {
        private ServiceProvider? serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            this.DispatcherUnhandledException += OnUnhandledException;
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigureServices(services);
            this.serviceProvider = services.BuildServiceProvider();

            this.MainWindow = this.serviceProvider.GetRequiredService<MainWindow>();
            this.MainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            this.serviceProvider?.Dispose();
            base.OnExit(e);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton(TimeProvider.System);
            services.AddSingleton(new AppPaths(AppContext.BaseDirectory));
            services.AddSingleton<ISettingsStore, JsonSettingsStore>();
            services.AddSingleton(provider => provider.GetRequiredService<ISettingsStore>().Load());
            services.AddSingleton<IThemeService, ThemeService>();
            services.AddSingleton<IShellService, ShellService>();
            services.AddSingleton<IFileTimes, FileTimes>();
            services.AddSingleton<IInstallDateResolver, InstallDateResolver>();
            services.AddSingleton<IAppCatalog, BcuAppCatalog>();
            services.AddSingleton<IProtectedPaths, ProtectedPaths>();
            services.AddSingleton<ILeftoverService, BcuLeftoverService>();
            services.AddSingleton<IUninstallRunner, BcuUninstallRunner>();
            services.AddSingleton<IUninstallDialogService, UninstallDialogService>();
            services.AddTransient<UninstallViewModel>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
        }

        private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(e.Exception.ToString(), "Bulk Uninstaller — error", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
