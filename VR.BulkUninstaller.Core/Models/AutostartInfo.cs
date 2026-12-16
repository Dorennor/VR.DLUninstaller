namespace VR.BulkUninstaller.Core.Models
{
    /// <summary>
    /// One autostart entry of an app (Run key, startup folder, task, service...), as found by the scan.
    /// </summary>
    public record AutostartInfo(string Name, string Location, string Command, bool IsEnabled);
}
