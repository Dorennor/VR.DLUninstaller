using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Core.Interfaces
{
    /// <summary>
    /// The startup manager (BCU): every autostart entry of the system and the changes BCU offers on them.
    /// Methods throw on failure (access denied, entry gone); the caller reports per entry.
    /// </summary>
    public interface IStartupService
    {
        /// <summary>
        /// All entries, read fresh each time, with their file icons.
        /// </summary>
        Task<IReadOnlyList<StartupItem>> LoadAsync();

        void SetEnabled(StartupItem item, bool enabled);

        void Delete(StartupItem item);

        void SetAllUsers(StartupItem item, bool allUsers);

        void MoveToRegistry(StartupItem item);

        /// <summary>
        /// BCU backup: a .reg file for registry entries, a copy of the link / task / service data otherwise.
        /// </summary>
        void CreateBackup(StartupItem item, string folder);

        /// <summary>
        /// Opens where the entries are defined: regedit, the Startup folder, Task Scheduler.
        /// </summary>
        void OpenDefinitions(IReadOnlyList<StartupItem> items);

        /// <summary>
        /// Starts the entry's command now (BCU "Run command").
        /// </summary>
        void RunCommand(StartupItem item);
    }
}
