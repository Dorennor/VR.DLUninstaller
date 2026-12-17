using VR.DLUninstaller.Models.Settings;

namespace VR.DLUninstaller.Interfaces
{
    public interface ISettingsStore
    {
        /// <summary>
        /// The saved settings, normalized; defaults when the file is missing or broken.
        /// </summary>
        AppSettings Load();

        /// <summary>
        /// Writes the settings atomically; I/O failures are ignored (the app only forgets its layout then).
        /// </summary>
        void Save(AppSettings settings);
    }
}