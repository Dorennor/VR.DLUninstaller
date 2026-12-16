using UninstallTools.Uninstaller;

using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Settings;

namespace VR.BulkUninstaller.Core.Services
{
    /// <summary>
    /// Runs BCU's <see cref="BulkUninstallTask"/> with the options from <see cref="UninstallSettings"/>.
    /// </summary>
    public class BcuUninstallRunner : IUninstallRunner
    {
        private readonly AppSettings settings;

        public BcuUninstallRunner(AppSettings settings)
        {
            this.settings = settings;
        }

        public IUninstallSession Start(IReadOnlyList<UninstallRequest> requests)
        {
            var items = new List<UninstallTaskItem>();
            var options = this.settings.Uninstall;

            foreach (var (app, wantQuiet) in requests)
            {
                var entry = app.Entry;
                var status = UninstallStatus.Waiting;

                if (!entry.IsValid)
                    status = UninstallStatus.Invalid;
                else if (entry.IsProtected && !this.settings.Uninstall.IgnoreBcuProtection)
                    status = UninstallStatus.Protected;

                var quiet = wantQuiet && entry.QuietUninstallPossible;
                items.Add(new(app, new BulkUninstallEntry(entry, quiet, status)));
            }

            var configuration = new BulkUninstallConfiguration(options.IgnoreBcuProtection, requests.Any(request => request.Quiet), options.Simulate,
                options.KillStuckQuiet, options.RetryFailedQuiet);
            var task = UninstallManager.CreateBulkUninstallTask([.. items.Select(item => item.Entry)], configuration);

            // As BCU: several at a time when allowed, but never two that show their own windows.
            task.OneLoudLimit = options.OneLoudAtATime;
            task.ConcurrentUninstallerCount = 1;

            if (options.RunConcurrently)
                task.ConcurrentUninstallerCount = options.MaxConcurrent;

            var session = new BcuUninstallSession(task, items);
            task.Start();

            return session;
        }
    }
}
