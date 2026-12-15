namespace VR.BulkUninstaller.Interfaces
{
    public interface IShellService
    {
        void OpenFolder(string path);

        /// <summary>
        /// Opens regedit at the key (regedit remembers the last key; an open regedit window is not moved).
        /// </summary>
        void OpenRegistryKey(string keyPath);
    }
}
