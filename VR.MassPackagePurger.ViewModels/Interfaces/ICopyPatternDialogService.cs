using VR.MassPackagePurger.Models;

namespace VR.MassPackagePurger.ViewModels.Interfaces
{
    public interface ICopyPatternDialogService
    {
        /// <summary>
        /// BCU "Copy to clipboard → Advanced" for the apps (modal).
        /// </summary>
        void Show(IReadOnlyList<InstalledApp> apps);
    }
}