using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models.Settings
{
    /// <summary>
    /// How the app list reacts to the mouse and keyboard (BCU "Misc" interface settings).
    /// </summary>
    public class InterfaceSettings
    {
        public DoubleClickAction DoubleClick { get; set; } = DoubleClickAction.ShowDetails;

        public DetailsView DetailsView { get; set; } = DetailsView.SlideOver;

        /// <summary>
        /// Open Default.bcul at start when it exists (BCU "Automatically load the default uninstall list").
        /// </summary>
        public bool AutoLoadDefaultList { get; set; }
    }
}
