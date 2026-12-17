namespace VR.MassPackagePurger.ViewModels.Interfaces
{
    public interface ISettingsDialogService
    {
        /// <summary>
        /// Shows the settings window. Returns true when saved settings need a new scan.
        /// </summary>
        bool Show();
    }
}