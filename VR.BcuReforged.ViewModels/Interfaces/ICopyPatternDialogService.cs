using VR.BcuReforged.Models;

namespace VR.BcuReforged.ViewModels.Interfaces
{
    public interface ICopyPatternDialogService
    {
        /// <summary>
        /// BCU "Copy to clipboard → Advanced" for the apps (modal).
        /// </summary>
        void Show(IReadOnlyList<InstalledApp> apps);
    }
}
