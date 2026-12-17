namespace VR.MassPackagePurger.ViewModels.Models
{
    public enum UninstallStep
    {
        Confirm,

        /// <summary>
        /// Programs that use the files about to be removed are still running.
        /// </summary>
        RunningApps,

        Preparing,
        Uninstalling,
        Finishing,
        Searching,
        Leftovers,
        Removing,
        Done,
    }
}