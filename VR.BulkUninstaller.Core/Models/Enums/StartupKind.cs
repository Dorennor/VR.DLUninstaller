namespace VR.BulkUninstaller.Core.Models.Enums
{
    /// <summary>
    /// Where an autostart entry lives (BCU startup manager filter).
    /// </summary>
    public enum StartupKind
    {
        /// <summary>
        /// Run / RunOnce registry values and Startup folder links.
        /// </summary>
        Startup,
        ScheduledTask,
        BrowserHelper,
        Service,
    }
}
