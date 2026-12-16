using VR.BulkUninstaller.ViewModels;

namespace VR.BulkUninstaller.Interfaces
{
    public interface IPropertiesDialogService
    {
        /// <summary>
        /// Shows the Properties window for the apps (modal, like BCU).
        /// </summary>
        void Show(IReadOnlyList<AppItemViewModel> apps);
    }
}
