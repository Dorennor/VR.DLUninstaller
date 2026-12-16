namespace VR.BulkUninstaller.Interfaces
{
    public interface IShellService
    {
        void OpenFolder(string path);

        /// <summary>
        /// Opens regedit at the key (regedit remembers the last key; an open regedit window is not moved).
        /// </summary>
        void OpenRegistryKey(string keyPath);

        /// <summary>
        /// Opens a web page (or any URL) in the default browser.
        /// </summary>
        void OpenUrl(string url);

        /// <summary>
        /// Starts a program in its own folder.
        /// </summary>
        void StartFile(string path);

        void CopyText(string text);
    }
}
