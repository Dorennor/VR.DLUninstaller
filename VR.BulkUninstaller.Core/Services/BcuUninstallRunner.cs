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

        public IUninstallSession Start(IReadOnlyList<InstalledApp> targets, bool preferQuiet)
        {
            var items = new List<UninstallTaskItem>();

            foreach (var app in targets)
            {
                var entry = app.Entry;
                var status = UninstallStatus.Waiting;

                if (!entry.IsValid)
                    status = UninstallStatus.Invalid;
                else if (entry.IsProtected && !this.settings.Uninstall.IgnoreBcuProtection)
                    status = UninstallStatus.Protected;

                var quiet = preferQuiet && entry.QuietUninstallPossible;
                items.Add(new(app, new BulkUninstallEntry(entry, quiet, status)));
            }

            var configuration = new BulkUninstallConfiguration(false, preferQuiet, this.settings.Uninstall.Simulate, true, true);
            var task = UninstallManager.CreateBulkUninstallTask([.. items.Select(item => item.Entry)], configuration);
            task.ConcurrentUninstallerCount = 1;

            var session = new BcuUninstallSession(task, items);
            task.Start();

            return session;
        }
    }
}
