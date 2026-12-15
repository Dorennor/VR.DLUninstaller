namespace VR.BulkUninstaller.Core.Models.Settings
{
    /// <summary>
    /// Normal (restored) bounds in device-independent pixels plus whether the window was maximized. A window closed while
    /// minimized keeps the state it had before minimizing.
    /// </summary>
    public class WindowPlacementSettings
    {
        public double? Left { get; set; }

        public double? Top { get; set; }

        public double? Width { get; set; }

        public double? Height { get; set; }

        public bool IsMaximized { get; set; } = true;

        public double FilterPaneWidth { get; set; } = 230;

        public double DetailsPaneWidth { get; set; } = 340;
    }
}
