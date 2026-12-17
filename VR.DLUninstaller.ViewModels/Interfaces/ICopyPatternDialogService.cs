using VR.DLUninstaller.Models;

namespace VR.DLUninstaller.ViewModels.Interfaces
{
    public interface ICopyPatternDialogService
    {
        /// <summary>
        /// BCU "Copy to clipboard → Advanced" for the apps (modal).
        /// </summary>
        void Show(IReadOnlyList<InstalledApp> apps);
    }
}