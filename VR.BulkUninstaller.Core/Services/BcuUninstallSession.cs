using UninstallTools.Uninstaller;

using VR.BulkUninstaller.Core.Helpers;
using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Services
{
    public class BcuUninstallSession : IUninstallSession
    {
        private readonly BulkUninstallTask task;
        private bool isDisposed;

        public BcuUninstallSession(BulkUninstallTask task, IReadOnlyList<UninstallTaskItem> items)
        {
            this.task = task;
            this.Items = items;
            this.task.OnStatusChanged += this.OnTaskStatusChanged;
        }

        public event EventHandler? Changed;

        public IReadOnlyList<UninstallTaskItem> Items { get; }

        public bool IsFinished => this.task.Finished;

        public void SkipCurrent()
        {
            foreach (var item in this.Items)
            {
                if (item.Entry.IsRunning)
                    item.Entry.SkipWaiting(false);
            }
        }

        public void StopAfterCurrent()
        {
            this.task.Aborted = true;
        }

        public void Skip(UninstallTaskItem item)
        {
            item.Entry.SkipWaiting(false);
        }

        public void Terminate(UninstallTaskItem item)
        {
            item.Entry.SkipWaiting(true);
        }

        public bool RunAgain(UninstallTaskItem item)
        {
            if (this.task.Finished || !item.CanRunAgain)
                return false;

            item.Entry.Reset();
            item.Entry.IsSilentPossible = false;
            this.Changed?.Invoke(this, EventArgs.Empty);

            return true;
        }

        public void BeginManual(UninstallTaskItem item)
        {
            item.Entry.Pause();
            this.Changed?.Invoke(this, EventArgs.Empty);
        }

        public void EndManual(UninstallTaskItem item, bool removed)
        {
            if (removed)
                item.Entry.ForceFinished();
            else
                item.Entry.Resume();

            this.Changed?.Invoke(this, EventArgs.Empty);
        }

        public IReadOnlyList<InstalledApp> GetLeftoverTargets()
        {
            var targets = new List<InstalledApp>();

            foreach (var item in this.Items)
            {
                var entry = item.App.Entry;
                var registryKeyExists = entry.RegKeyStillExists();
                var hasFiles = InstallFolderHasFiles(item.App.InstallLocation);

                if (LeftoverTargetRule.ShouldSearch(item.State, registryKeyExists, hasFiles))
                    targets.Add(item.App);
            }

            return targets;
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (this.isDisposed)
                return;

            if (disposing)
            {
                this.task.OnStatusChanged -= this.OnTaskStatusChanged;
                this.task.Dispose();
            }

            this.isDisposed = true;
        }

        /// <summary>
        /// An install folder with only empty subfolders left counts as gone (that is what leftovers are).
        /// </summary>
        private static bool InstallFolderHasFiles(string? folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
                return false;

            try
            {
                return Directory.Exists(folder) && Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Any();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Can't look inside: assume it is still installed, so nothing gets searched by mistake.
                return true;
            }
        }

        private void OnTaskStatusChanged(object? sender, EventArgs e)
        {
            this.Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
