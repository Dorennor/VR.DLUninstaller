namespace VR.BulkUninstaller.Core.Models.Enums
{
    /// <summary>
    /// Tabs of the Properties window (BCU: Overview, Uninstaller information, Registry, Certificate; autostart entries are shown from <see cref="InstalledApp.Autostart"/>).
    /// </summary>
    public enum PropertyPage
    {
        Overview,
        Uninstaller,
        Registry,
        Certificate,
    }
}
