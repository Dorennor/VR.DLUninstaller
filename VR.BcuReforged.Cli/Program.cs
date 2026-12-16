using System.Text;

using Microsoft.Extensions.DependencyInjection;

using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models.Storage;
using VR.BulkUninstaller.Core.Services;

namespace VR.BulkUninstaller.Cli
{
    public static class Program
    {
        public static async Task<int> Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var options = CliArguments.Parse(args, out var error);

            if (options is null)
            {
                Console.Error.WriteLine(error);
                Console.Error.WriteLine();
                Console.Error.WriteLine(CliHelp.Text);

                return CliExitCodes.Invalid;
            }

            if (options.Command == CliArguments.Help)
            {
                Console.WriteLine(CliHelp.Text);

                return CliExitCodes.Success;
            }

            try
            {
                using var services = CreateServices();
                var app = services.GetRequiredService<CliApp>();

                return await app.RunAsync(options);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException)
            {
                Console.Error.WriteLine("Error: " + exception.Message);

                return CliExitCodes.Error;
            }
        }

        private static ServiceProvider CreateServices()
        {
            var services = new ServiceCollection();
            services.AddSingleton(TimeProvider.System);
            services.AddSingleton(new AppPaths(AppContext.BaseDirectory));
            services.AddSingleton<ISettingsStore, JsonSettingsStore>();

            // The GUI's settings, read once; the console changes them only in memory (dry run) and never saves them.
            services.AddSingleton(provider => provider.GetRequiredService<ISettingsStore>().Load());
            services.AddSingleton<ITextProvider, CliTexts>();
            services.AddSingleton<IFileTimes, FileTimes>();
            services.AddSingleton<IInstallDateResolver, InstallDateResolver>();
            services.AddSingleton<IAppCatalog, BcuAppCatalog>();
            services.AddSingleton<IProtectedPaths, ProtectedPaths>();
            services.AddSingleton<ILeftoverService, BcuLeftoverService>();
            services.AddSingleton<IUninstallRunner, BcuUninstallRunner>();
            services.AddSingleton<IUninstallListService, UninstallListService>();
            services.AddSingleton<IAppExporter, AppExporter>();
            services.AddSingleton<IUninstallHooks, UninstallHooks>();
            services.AddSingleton<CliApp>();

            return services.BuildServiceProvider();
        }
    }
}
