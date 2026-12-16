using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Interfaces
{
    public interface ICopyPatternDialogService
    {
        /// <summary>
        /// BCU "Copy to clipboard → Advanced" for the apps (modal).
        /// </summary>
        void Show(IReadOnlyList<InstalledApp> apps);
    }
}
