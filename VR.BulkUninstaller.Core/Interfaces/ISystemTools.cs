namespace VR.BulkUninstaller.Core.Interfaces
{
    /// <summary>
    /// BCU Tools menu: Windows tools started from the app.
    /// </summary>
    public interface ISystemTools
    {
        bool IsRestoreAvailable { get; }

        /// <summary>
        /// Creates a restore point now; returns an error text or null on success.
        /// </summary>
        Task<string?> CreateRestorePointAsync(string description);

        void StartDiskCleanup();

        /// <summary>
        /// Enables .NET Framework 3.5 with DISM in a console window (asks Windows Update for the files).
        /// </summary>
        void InstallNetFx3();

        void OpenProgramsAndFeatures();

        void OpenSystemRecovery();
    }
}
